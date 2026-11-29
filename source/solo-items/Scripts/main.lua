-- Runs only when the app leaves a request (picked up automatically within ~1 s) or on F11.
-- Never scans the world; the background loops touch files only, game objects only while a request runs.
local H = require('UEHelpers')
local src = debug.getinfo(1, 'S').source:gsub('^@', '')
local dir = src:match('^(.*[/\\])')
local root = dir .. '../'
local allowed = dofile(dir .. 'catalog.lua')
local request = root .. 'request.txt'
local processing = root .. 'processing.txt'
local status = root .. 'status.txt'
local cancel = root .. 'cancel.txt'
local teleport = root .. 'teleport.txt'
local teleportBack = root .. 'teleport-back.txt'
local here = root .. 'here.txt'
local timeReq = root .. 'time.txt'
local genesReq = root .. 'genes.txt'
local genesHere = root .. 'genes-here.txt'
local MAX_QUANTITY, BATCH_SIZE = 1000, 25
local busy = false
-- File-only liveness: no UObject lookup or game-thread work in this loop.
local session = os.time()
local function heartbeat()
    local path = root .. 'heartbeat.txt'
    local f = io.open(path .. '.tmp', 'w')
    if f then
        f:write('1|' .. os.time() .. '|' .. session .. '|LOADED'); f:close()
        os.remove(path); os.rename(path .. '.tmp', path)
    end
    return false
end
heartbeat()
if type(LoopAsync) == 'function' then LoopAsync(3000, function() pcall(heartbeat); return false end) end
-- Explicit F11 only; never cache world objects across calls.
local function soloMode(pc, player)
    if not (pc and pc:IsValid() and player and player:IsValid() and pc:IsLocalController() == true) then return 'WAITING' end
    local system = StaticFindObject('/Script/Engine.Default__KismetSystemLibrary')
    if not (system and system:IsValid()) then return 'WAITING' end
    if system:IsStandalone(pc) == true then return 'SINGLE' end
    if pc:HasAuthority() ~= true then return 'MULTI' end
    local gameplay = StaticFindObject('/Script/Engine.Default__GameplayStatics')
    if not (gameplay and gameplay:IsValid()) then return 'WAITING' end
    local mode = gameplay:GetGameMode(pc)
    if not (mode and mode:IsValid()) then return 'WAITING' end
    local players, spectators = mode:GetNumPlayers(), mode:GetNumSpectators()
    if type(players) ~= 'number' or type(spectators) ~= 'number' or players < 1 or spectators < 0 then return 'WAITING' end
    if players == 1 and spectators == 0 then return 'HOST' end
    return 'MULTI'
end
local function probeWorld()
    local state = 'WAITING'
    local ok = pcall(function()
        local pc, player = H.GetPlayerController(), H.GetPlayer()
        state = soloMode(pc, player)
    end)
    if not ok then state = 'WAITING' end
    local f = io.open(root .. 'world-check.txt', 'w')
    if f then f:write('1|' .. os.time() .. '|' .. session .. '|' .. state); f:close() end
end
local function writeStatus(id, state, count, detail)
    local f = io.open(status, 'w')
    if f then f:write(table.concat({id, state, tostring(count), (tostring(detail or ''):gsub('[\r\n|]', ' '))}, '|')); f:close() end
end
-- A request made before this game start must never execute on a later keypress.
os.remove(request)
os.remove(processing)
os.remove(teleport)
os.remove(timeReq)
os.remove(genesReq)
writeStatus('-', 'READY', 0, 'F11')
local function process()
    local f = io.open(request, 'r')
    if not f then busy = false; return end
    local text = f:read(4097); f:close()
    if not os.rename(request, processing) then busy = false; return end
    local id, timestamp, item, payload = text:match('^([a-f0-9]+)|(%d+)|([A-Za-z0-9_]+)|([^|]+)%s*$')
    local quantity, entries, entryIndex, entrySent = 0, {}, 1, 0
    local sent, done = 0, false
    local started = os.time()
    local function finish(state, detail)
        if done then return end
        done = true
        writeStatus(id or '-', state, sent, detail)
        os.remove(processing)
        busy = false
    end
    local function cancelled()
        local c = io.open(cancel, 'r')
        if not c then return false end
        local value = c:read(64); c:close()
        return value == id
    end
    local ok, err = pcall(function()
        assert(#text <= 4096 and id and #id == 32, 'Invalid request')
        local age = os.time() - tonumber(timestamp)
        assert(age >= -5 and age <= 120, 'Request expired; prepare again')
        local seen, canonical = {}, {}
        local function add(name, count)
            count = tonumber(count)
            assert(name and allowed[name] and count and count >= 1 and count <= MAX_QUANTITY and count % 1 == 0 and not seen[name], 'Invalid item or quantity')
            seen[name] = true; quantity = quantity + count
            assert(quantity <= MAX_QUANTITY and #entries < 20, 'Set limit exceeded')
            entries[#entries+1] = {item=name, count=count}
        end
        if item == 'SET' then
            for part in payload:gmatch('[^,]+') do
                local name, count = part:match('^([A-Za-z0-9_]+):(%d+)$')
                add(name, count); canonical[#canonical+1] = part
            end
            assert(#entries > 0 and table.concat(canonical, ',') == payload, 'Invalid set format')
        else
            assert(payload:match('^%d+%s*$'), 'Invalid quantity')
            add(item, payload)
        end
        assert(quantity <= BATCH_SIZE or type(ExecuteWithDelay) == 'function', 'Delayed processing unavailable')
        local pc, player = H.GetPlayerController(), H.GetPlayer()
        assert(pc and pc:IsValid() and player and player:IsValid(), 'Enter a single-player world first')
        local initialMode = soloMode(pc, player)
        assert(initialMode == 'SINGLE' or initialMode == 'HOST', 'Single-player host required')
        local controllerAddress, playerAddress = pc:GetAddress(), player:GetAddress()
        local controllerName, playerName = pc:GetFullName(), player:GetFullName()
        local library = StaticFindObject('/Script/Icarus.Default__ItemTemplateLibrary')
        assert(library and library:IsValid(), 'Template library unavailable')
        for _, entry in ipairs(entries) do assert(library:IsValidName(FName(entry.item)) == true, 'Template not available in this game version') end
        -- Keep primitive identity only across delayed callbacks, not UObject wrappers.
        pc, player, library = nil, nil, nil
        local step
        step = function()
            if done then return end
            local success, why = pcall(function()
                if cancelled() then finish('CANCELLED', 'Requested by user'); return end
                assert(os.time() - started <= 30, 'Request processing timeout')
                local currentPC, currentPlayer = H.GetPlayerController(), H.GetPlayer()
                assert(currentPC and currentPC:IsValid() and currentPlayer and currentPlayer:IsValid(), 'World changed')
                assert(currentPC:GetAddress() == controllerAddress and currentPlayer:GetAddress() == playerAddress and currentPC:GetFullName() == controllerName and currentPlayer:GetFullName() == playerName, 'Player changed; prepare again')
                local mode = soloMode(currentPC, currentPlayer)
                assert(mode == 'SINGLE' or mode == 'HOST', '혼자 플레이하는 호스트인지 확인하지 못했거나 다른 플레이어가 접속했습니다.')
                local lib = StaticFindObject('/Script/Icarus.Default__ItemTemplateLibrary')
                assert(lib and lib:IsValid(), 'Template library unavailable')
                local checkedItem
                for i = 1, math.min(BATCH_SIZE, quantity - sent) do
                    local entry = entries[entryIndex]
                    if checkedItem ~= entry.item then assert(lib:IsValidName(FName(entry.item)) == true, 'Template not available in this game version'); checkedItem = entry.item end
                    assert(currentPC:IsValid() and currentPlayer:IsValid(), 'World changed')
                    currentPC:AddItemToInventory({RowName=FName(entry.item), DataTableName=FName('D_ItemTemplate')})
                    sent = sent + 1
                    entrySent = entrySent + 1
                    if entrySent >= entry.count then entryIndex = entryIndex + 1; entrySent = 0 end
                end
                if sent >= quantity then finish('SENT', item); return end
                writeStatus(id, 'WORKING', sent, quantity)
                ExecuteWithDelay(100, function()
                    local queued, failure = pcall(function() ExecuteInGameThread(step) end)
                    if not queued then finish('ERROR', failure) end
                end)
            end)
            if not success then finish('ERROR', why) end
        end
        step()
    end)
    if not ok then finish('ERROR', err) end
end
local function run()
    if busy then return end
    busy = true
    local ok, err = pcall(function()
        ExecuteInGameThread(function()
            probeWorld()
            local success, why = pcall(process)
            if not success then writeStatus('-', 'ERROR', 0, why); busy = false end
        end)
    end)
    if not ok then busy = false; writeStatus('-', 'ERROR', 0, err) end
end
-- Teleport (single-player tool only): id|time|HERE  /  id|time|GO|world|x|y|z  /  id|time|BACK
local MAP_LIMIT = 700000
local REST_RANGE = 10000 -- 100 m
local function worldOf(player)
    local name = player:GetFullName() or ''
    return name:match('(Terrain_%d+)') or name:match('/Game/Maps/([%w_]+)') or '?'
end
local function writeLine(path, text)
    local f = io.open(path .. '.tmp', 'w')
    if f then f:write(text); f:close(); os.remove(path); os.rename(path .. '.tmp', path) end
end
local function readLine(path, limit)
    local f = io.open(path, 'r'); if not f then return nil end
    local t = f:read(limit or 512); f:close(); return t
end
local function processTeleport()
    local text = readLine(teleport, 512)
    os.remove(teleport)
    if not text then busy = false; return end
    local id, timestamp, cmd, rest = text:match('^([a-f0-9]+)|(%d+)|(%u+)|?(.-)%s*$')
    local ok, err = pcall(function()
        assert(id and #id == 32, 'Invalid request')
        local age = os.time() - tonumber(timestamp)
        assert(age >= -5 and age <= 60, 'Request expired; try again')
        local pc, player = H.GetPlayerController(), H.GetPlayer()
        assert(pc and pc:IsValid() and player and player:IsValid(), 'Enter a single-player world first')
        local mode = soloMode(pc, player)
        assert(mode == 'SINGLE' or mode == 'HOST', 'Single-player host required')
        local world = worldOf(player)
        local loc = player:K2_GetActorLocation()
        assert(loc and loc.X, 'Position unavailable')
        local function at(x, y, z) return string.format('%s|%d|%d|%d', world, math.floor(x + 0.5), math.floor(y + 0.5), math.floor(z + 0.5)) end
        if cmd == 'HERE' then
            writeLine(here, id .. '|' .. at(loc.X, loc.Y, loc.Z))
            writeStatus(id, 'SENT', 0, 'HERE'); return
        end
        local target
        if cmd == 'GO' then
            local w, x, y, z = rest:match('^([%w_]+)|(%-?%d+)|(%-?%d+)|(%-?%d+)$')
            target = {w = w, x = tonumber(x), y = tonumber(y), z = tonumber(z)}
        elseif cmd == 'BACK' then
            local w, x, y, z = (readLine(teleportBack, 128) or ''):match('^([%w_]+)|(%-?%d+)|(%-?%d+)|(%-?%d+)')
            assert(w, 'No previous position yet')
            target = {w = w, x = tonumber(x), y = tonumber(y), z = tonumber(z)}
        else error('Unknown command') end
        assert(target.w and target.x and target.y and target.z, 'Invalid position')
        assert(target.w == world, 'That place is on another map (' .. tostring(target.w) .. ')')
        assert(math.abs(target.x) <= MAP_LIMIT and math.abs(target.y) <= MAP_LIMIT and math.abs(target.z) <= 200000, 'Position outside the map')
        writeLine(teleportBack, at(loc.X, loc.Y, loc.Z))
        local rot = player:K2_GetActorRotation()
        -- arrive a little above the spot so the character does not start inside the ground
        local yaw = rot and rot.Yaw or 0
        -- TeleportTo refuses spots its collision test thinks are blocked (often a saved spot right at
        -- ground level). Try a little higher, then place the character directly without that test.
        local moved = false
        for _, lift in ipairs({150, 400}) do
            if player:K2_TeleportTo({X = target.x, Y = target.y, Z = target.z + lift}, {Pitch = 0, Yaw = yaw, Roll = 0}) ~= false then moved = true; break end
        end
        if not moved then
            pcall(function() player:K2_SetActorLocation({X = target.x, Y = target.y, Z = target.z + 150}, false, {}, true) end)
            local now = player:K2_GetActorLocation()
            moved = now and math.abs(now.X - target.x) < 300 and math.abs(now.Y - target.y) < 300
        end
        assert(moved, 'The game refused the move (blocked spot)')
        writeStatus(id, 'SENT', 0, 'TELEPORT')
    end)
    if not ok then writeStatus(id or '-', 'ERROR', 0, err) end
    busy = false
end
local function runTeleport()
    if busy then return end
    busy = true
    local ok, err = pcall(function() ExecuteInGameThread(function()
        local success, why = pcall(processTeleport)
        if not success then writeStatus('-', 'ERROR', 0, why); busy = false end
    end) end)
    if not ok then busy = false; writeStatus('-', 'ERROR', 0, err) end
end
-- Game time (single-player tool only): id|time|HOUR|0-23  /  id|time|SPEED|percent(25-400), loaded world only
local function processTime()
    local text = readLine(timeReq, 256)
    os.remove(timeReq)
    if not text then busy = false; return end
    local id, timestamp, cmd, value = text:match('^([a-f0-9]+)|(%d+)|(%u+)|(%d+)%s*$')
    local ok, err = pcall(function()
        assert(id and #id == 32, 'Invalid request')
        local age = os.time() - tonumber(timestamp)
        assert(age >= -5 and age <= 60, 'Request expired; try again')
        local pc, player = H.GetPlayerController(), H.GetPlayer()
        assert(pc and pc:IsValid() and player and player:IsValid(), 'Enter a single-player world first')
        local mode = soloMode(pc, player)
        assert(mode == 'SINGLE' or mode == 'HOST', 'Single-player host required')
        if cmd == 'REST' then
            -- End the after-birth / after-mating rest (Animal_Resting) of animals near the player.
            -- Its length is fixed inside the game, so it is shortened to 1 s and left to expire normally.
            assert(type(FindAllOf) == 'function', 'Search unavailable')
            local me = player:K2_GetActorLocation()
            assert(me and me.X, 'Position unavailable')
            local seen, done = 0, 0
            for _, c in ipairs(FindAllOf('ModifierStateComponent') or {}) do
                local okRow, row = pcall(function() return c:IsValid() and c.DataRowHandleNew.RowName:ToString() end)
                if okRow and row == 'Animal_Resting' then
                    local owner = c:GetOwner()
                    local at = owner and owner:IsValid() and owner:K2_GetActorLocation()
                    if at and at.X then
                        local dx, dy, dz = (at.X - me.X) * 1.0, (at.Y - me.Y) * 1.0, (at.Z - me.Z) * 1.0
                        if dx * dx + dy * dy + dz * dz <= REST_RANGE * REST_RANGE then
                            seen = seen + 1
                            pcall(function() c:SetModifierLifeTime(1.0) end)
                            if not (type(c.RemainingTime) == 'number' and c.RemainingTime <= 2) then pcall(function() c.RemainingTime = 1.0 end) end
                            if type(c.RemainingTime) == 'number' and c.RemainingTime <= 2 then done = done + 1 end
                        end
                    end
                end
            end
            assert(seen > 0, 'No resting animal within 100 m')
            assert(done > 0, 'The game did not accept the change')
            writeStatus(id, 'SENT', done, 'REST')
            return
        end
        local tod = FindFirstOf('TimeOfDaySubsystem')
        assert(tod and tod:IsValid(), 'Game clock not found')
        local n = tonumber(value)
        if cmd == 'HOUR' then
            assert(n and n >= 0 and n <= 23, 'Hour must be 0-23')
            tod:SetTimeOfDayHour(n)
            writeStatus(id, 'SENT', 0, 'TIME')
        elseif cmd == 'SPEED' then
            assert(n and n >= 25 and n <= 400, 'Speed must be 25-400%')
            -- SetTimeScale crashed once when it ran while a world was loading (null time curve).
            -- So: only on a world that is fully up, and only after it is still the same world 5 s later.
            assert(type(ExecuteWithDelay) == 'function', 'Delayed processing unavailable')
            local hour = tod:GetTimeOfDayHour()
            local base = tod:GetTimeScale()
            assert(type(hour) == 'number' and type(base) == 'number' and base > 0, 'World is still loading; try again in a moment')
            local who, clock = player:GetAddress(), tod:GetAddress()
            writeStatus(id, 'WAIT', 0, 'TIME')
            ExecuteWithDelay(5000, function() ExecuteInGameThread(function()
                local ok2, err2 = pcall(function()
                    local p2, c2 = H.GetPlayer(), H.GetPlayerController()
                    assert(p2 and p2:IsValid() and p2:GetAddress() == who, 'World changed; try again')
                    local m2 = soloMode(c2, p2); assert(m2 == 'SINGLE' or m2 == 'HOST', 'Single-player host required')
                    local t2 = FindFirstOf('TimeOfDaySubsystem')
                    assert(t2 and t2:IsValid() and t2:GetAddress() == clock, 'World changed; try again')
                    local b2 = t2:GetTimeScale(); assert(type(b2) == 'number' and b2 > 0, 'World is still loading; try again in a moment')
                    local file = root .. 'time-base.txt'
                    -- remember the game's own scale once, so percentages are always of the original speed
                    local saved = tonumber(readLine(file, 32) or '')
                    if not saved or saved <= 0 then saved = b2; writeLine(file, tostring(b2)) end
                    t2:SetTimeScale(saved * n / 100)
                    writeStatus(id, 'SENT', 0, 'TIME')
                end)
                if not ok2 then writeStatus(id, 'ERROR', 0, err2) end
            end) end)
        else error('Unknown command') end
    end)
    if not ok then writeStatus(id or '-', 'ERROR', 0, err) end
    busy = false
end
local function runTime()
    if busy then return end
    busy = true
    local ok, err = pcall(function() ExecuteInGameThread(function()
        local success, why = pcall(processTime)
        if not success then writeStatus('-', 'ERROR', 0, why); busy = false end
    end) end)
    if not ok then busy = false; writeStatus('-', 'ERROR', 0, err) end
end
-- Genetics (single-player tool only): id|time|READ  /  id|time|SET|v1,...,v7 for the animal nearest the player (within 15 m).
-- Order: Vitality, Endurance, Muscle, Agility, Toughness, Hardiness, Utility (the 7 axes of the in-game genetics chart).
local GENES = {'Vitality', 'Endurance', 'Muscle', 'Agility', 'Toughness', 'Hardiness', 'Utility'}
local GENE_RANGE, GENE_MAX = 1500, 100
local function nearestGenetics(player)
    assert(type(FindAllOf) == 'function', 'Search unavailable')
    local me = player:K2_GetActorLocation()
    assert(me and me.X, 'Position unavailable')
    local best, bestOwner, bestD
    for _, g in ipairs(FindAllOf('GeneticsComponent') or {}) do
        local ok, owner = pcall(function() return g:IsValid() and g:GetOwner() end)
        if ok and owner and owner:IsValid() and owner:GetAddress() ~= player:GetAddress() then
            local at = owner:K2_GetActorLocation()
            if at and at.X then
                local dx, dy, dz = (at.X - me.X) * 1.0, (at.Y - me.Y) * 1.0, (at.Z - me.Z) * 1.0
                local d = dx * dx + dy * dy + dz * dz
                if d <= GENE_RANGE * GENE_RANGE and (not bestD or d < bestD) then best, bestOwner, bestD = g, owner, d end
            end
        end
    end
    assert(best, 'No animal within 15 m; stand right next to it')
    return best, bestOwner
end
local function readGenes(g)
    local arr = g.CreatureGenetics
    local n = arr:GetArrayNum()
    local values, slots = {}, {}
    for i = 1, n do
        local e = arr[i]
        local name = e.GeneticValue.RowName:ToString()
        values[name] = e.Value; slots[name] = i
    end
    return values, slots, arr
end
local function processGenes()
    local text = readLine(genesReq, 256)
    os.remove(genesReq)
    if not text then busy = false; return end
    local id, timestamp, cmd, rest = text:match('^([a-f0-9]+)|(%d+)|(%u+)|?(.-)%s*$')
    local ok, err = pcall(function()
        assert(id and #id == 32, 'Invalid request')
        local age = os.time() - tonumber(timestamp)
        assert(age >= -5 and age <= 60, 'Request expired; try again')
        local pc, player = H.GetPlayerController(), H.GetPlayer()
        assert(pc and pc:IsValid() and player and player:IsValid(), 'Enter a single-player world first')
        local mode = soloMode(pc, player)
        assert(mode == 'SINGLE' or mode == 'HOST', 'Single-player host required')
        local g, owner = nearestGenetics(player)
        local name = (owner:GetFName():ToString() or '?'):gsub('[|\r\n]', ' ')
        local function report(values)
            local out = {}
            for i, k in ipairs(GENES) do out[i] = tostring(values[k] or -1) end
            writeLine(genesHere, id .. '|' .. name .. '|' .. table.concat(out, ','))
        end
        if cmd == 'READ' then
            report((readGenes(g)))
            writeStatus(id, 'SENT', 0, 'GENES_READ'); return
        end
        assert(cmd == 'SET', 'Unknown command')
        local want = {}
        for v in rest:gmatch('%-?%d+') do want[#want + 1] = tonumber(v) end
        assert(#want == #GENES, 'Seven values required')
        for _, v in ipairs(want) do assert(v >= 0 and v <= GENE_MAX, 'Each value must be 0-' .. GENE_MAX) end
        local _, slots, arr = readGenes(g)
        local changed = 0
        for i, k in ipairs(GENES) do
            local slot = slots[k]
            if slot then arr[slot].Value = want[i]; changed = changed + 1 end
        end
        assert(changed > 0, 'This animal has no genetics yet')
        -- let the game refresh the chart and the stats that come from genetics
        pcall(function() g:OnRep_GeneticValues() end)
        pcall(function() g:OnCreatureLevelUpdated() end)
        local after = readGenes(g)
        report(after)
        writeStatus(id, 'SENT', changed, 'GENES')
    end)
    if not ok then writeStatus(id or '-', 'ERROR', 0, err) end
    busy = false
end
local function runGenes()
    if busy then return end
    busy = true
    local ok, err = pcall(function() ExecuteInGameThread(function()
        local success, why = pcall(processGenes)
        if not success then writeStatus('-', 'ERROR', 0, why); busy = false end
    end) end)
    if not ok then busy = false; writeStatus('-', 'ERROR', 0, err) end
end
-- F11 still works (and also checks single-world readiness without a request).
RegisterKeyBind(Key.F11, run)
-- Automatic pickup: a file check every second; game work happens only when a request file exists.
local function pending()
    if busy then return false end
    local f = io.open(request, 'r')
    if not f then return false end
    f:close()
    return true
end
if type(LoopAsync) == 'function' then
    LoopAsync(1000, function()
        if pending() then pcall(run)
        elseif not busy then
            local f = io.open(teleport, 'r'); if f then f:close(); pcall(runTeleport)
            else local t = io.open(timeReq, 'r'); if t then t:close(); pcall(runTime)
            else local gq = io.open(genesReq, 'r'); if gq then gq:close(); pcall(runGenes) end end end
        end
        return false
    end)
end
print('[IcarusSoloItems] Ready: requests are picked up automatically (F11 also works); 20 kinds / 1000 total, 25 calls per batch.\n')
