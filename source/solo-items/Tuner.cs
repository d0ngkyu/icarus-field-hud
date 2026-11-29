using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Threading.Tasks;

public sealed class TuneValues {
    public int Health=100, Stamina=100, Oxygen=100, Food=100, Water=100, Weight=100, Durability=100, Speed=100;
    // extra character talent points, added to whatever the game already grants (0 = none)
    public int Talent=0;
    // tamed animals: percent of the game's pregnancy time and juvenile growing (taming) time; 100 = unchanged
    public int Gestation=100, Growth=100;
    // solo points: 0 = game default, 1 = earn them at the talent-point rate (curve swap)
    public int Solo=0;
    // cap on the sum of a bred animal's genetic values (game default 60)
    public int Genetics=60;
    // no effect since 0.5.3 (kept so older settings files still load)
    public int Recovery=100;
    // tamed animals' stats, percent added through the player's BaseTamedCreature* stats (0 = unchanged); Hunger is negative (less food/water)
    public int TameHealth=0, TameStamina=0, TameDamage=0, TameArmor=0, TameSpeed=0, TameWeight=0, TameHunger=0;
    public const int MaxTalent=60, MinTalent=-30;
    public bool IsDefault {get{return Health==100&&Stamina==100&&Oxygen==100&&Food==100&&Water==100&&Weight==100&&Durability==100&&Speed==100&&Talent==0&&Gestation==100&&Growth==100&&Solo==0&&Genetics==60&&TameHealth==0&&TameStamina==0&&TameDamage==0&&TameArmor==0&&TameSpeed==0&&TameWeight==0&&TameHunger==0;}}
    public void Validate(){
        if(TameHealth<0||TameHealth>300||TameStamina<0||TameStamina>300||TameWeight<0||TameWeight>300||TameDamage<0||TameDamage>200||TameArmor<0||TameArmor>50||TameSpeed<0||TameSpeed>50||TameHunger<-90||TameHunger>0||Recovery<1||Recovery>100||Health<100||Health>1000||Solo<0||Solo>1||Genetics<60||Genetics>120||Gestation<1||Gestation>100||Growth<1||Growth>100||Weight<100||Weight>500||Durability<100||Durability>500||Speed<100||Speed>200||Talent<MinTalent||Talent>MaxTalent||new[]{Stamina,Oxygen,Food,Water}.Any(x=>x<0||x>100)) throw new Exception("설정 범위를 확인해 주세요.");
    }
}
public sealed class TuneRecord {
    public string Game,DataHash,ModHash,Time;
    public TuneValues Values;
}
public static class Tuner {
    public static readonly string StateDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"IcarusSoloTools");
    public const string ModName="998-IcarusSoloTools_P.pak";
    public const string Stats="Stats/D_CharacterStartingStats.json", Actions="Tools/D_StaminaActionCosts.json", Durable="Traits/D_Durable.json", Talents="Talents/D_PlayerTalentModifiers.json";
    public const string TalentRow="IcarusSoloTools_TalentBonus";
    public const string Tames="AI/D_Tames.json", Growth="Character/D_CharacterGrowth.json", Gameplay="Config/D_GameplayConfig.json";
    public const string Mount="../../../Icarus/Content/data/";
    static readonly Encoding Utf8=new UTF8Encoding(false);
    public static JavaScriptSerializer Json(){return new JavaScriptSerializer{MaxJsonLength=16000000};}
    public static string Hash(string path){using(var f=File.OpenRead(path))using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(f)).Replace("-","").ToLowerInvariant();}
    public static bool Running(){
        foreach(var name in new[]{"Icarus","Icarus-Win64-Shipping","IcarusServer","IcarusServer-Win64-Shipping"}){
            var ps=Process.GetProcessesByName(name);bool found=ps.Length>0;foreach(var p in ps)p.Dispose();if(found)return true;
        }return false;
    }
    public static void Stopped(){if(Running())throw new Exception("게임을 먼저 종료해 주세요. 설정은 다음 게임 실행부터 적용됩니다.");}
    static string Key(string game){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(Utf8.GetBytes(Path.GetFullPath(game).ToLowerInvariant()))).Replace("-","").Substring(0,16);}
    static string RecordPath(string game){return Path.Combine(StateDir,"tuning-"+Key(game)+".json");}
    public static TuneRecord ReadRecord(string game){var p=RecordPath(game);return File.Exists(p)?Json().Deserialize<TuneRecord>(File.ReadAllText(p,Utf8)):null;}
    public static void Atomic(string path,string text){
        Directory.CreateDirectory(Path.GetDirectoryName(path));string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";File.WriteAllText(temp,text,Utf8);
        try{if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}finally{if(File.Exists(temp))File.Delete(temp);}
    }
    static string Q(string s){if(s.Contains("\""))throw new Exception("잘못된 파일 경로입니다.");return "\""+s+"\"";}
    static string Run(string repak,string args){
        using(var p=new Process{StartInfo=new ProcessStartInfo(repak,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Utf8,StandardErrorEncoding=Utf8}}){
            p.Start();var output=p.StandardOutput.ReadToEndAsync();var error=p.StandardError.ReadToEndAsync();
            if(!p.WaitForExit(30000)){p.Kill();throw new Exception("게임 데이터 확인 시간이 초과되었습니다.");}
            Task.WaitAll(output,error);if(p.ExitCode!=0)throw new Exception("데이터 도구 오류: "+error.Result.Trim());return output.Result;
        }
    }
    static string MountOf(string repak,string pak){var text=Run(repak,"info "+Q(pak));var line=text.Split('\n').FirstOrDefault(x=>x.StartsWith("mount point: "));if(line==null)throw new Exception("게임 데이터 경로를 확인하지 못했습니다.");return line.Substring(13).TrimEnd('\r');}
    public static string ReadTable(string repak,string pak,string name){return Run(repak,"get --strip-prefix "+Q(MountOf(repak,pak))+" "+Q(pak)+" "+Q(name));}
    static Dictionary<string,object> Obj(object x){var d=x as Dictionary<string,object>;if(d==null)throw new Exception("지원하지 않는 게임 데이터입니다.");return d;}
    static IEnumerable<Dictionary<string,object>> Rows(Dictionary<string,object> d){return ((IEnumerable)d["Rows"]).Cast<object>().Select(Obj);}
    static string Ref(Dictionary<string,object>d,string key){object x;if(!d.TryGetValue(key,out x))return "None";var r=Obj(x);return r.ContainsKey("RowName")?(string)r["RowName"]:"None";}
    static void Scale(Dictionary<string,object>d,string key,int percent,bool required){
        if(!d.ContainsKey(key)){if(required)throw new Exception("게임 기본값이 바뀌었습니다: "+key);return;}
        decimal v=Convert.ToDecimal(d[key]);if(v<0)throw new Exception("게임 수치가 예상과 다릅니다.");
        d[key]=(int)Math.Round(v*percent/100m,MidpointRounding.AwayFromZero);
    }
    public static Dictionary<string,string> Transform(string stats,string actions,string durable,string items,TuneValues v){return Transform(stats,actions,durable,items,null,null,v);}
    public static Dictionary<string,string> Transform(string stats,string actions,string durable,string items,string talents,TuneValues v){return Transform(stats,actions,durable,items,talents,null,v);}
    public static Dictionary<string,string> Transform(string stats,string actions,string durable,string items,string talents,string tames,TuneValues v){return Transform(stats,actions,durable,items,talents,tames,null,v);}
    public static Dictionary<string,string> Transform(string stats,string actions,string durable,string items,string talents,string tames,string growth,TuneValues v){return Transform(stats,actions,durable,items,talents,tames,growth,null,v);}
    public static Dictionary<string,string> Transform(string stats,string actions,string durable,string items,string talents,string tames,string growth,string gameplay,TuneValues v){
        v.Validate();var result=new Dictionary<string,string>();
        var s=Obj(Json().DeserializeObject(stats));var row=Rows(s).Single(x=>(string)x["Name"]=="Base_Stats");var values=Obj(row["StatsGranted"]);
        foreach(var pair in new[]{new KeyValuePair<string,int>("BaseMaximumHealth_+",v.Health),new KeyValuePair<string,int>("BaseWeightCapacity_+",v.Weight),new KeyValuePair<string,int>("SprintMovementSpeedCoefficient_%",v.Speed),new KeyValuePair<string,int>("BaseOxygenConsumptionPerHour_+",v.Oxygen),new KeyValuePair<string,int>("BaseFoodConsumptionPerHour_+",v.Food),new KeyValuePair<string,int>("BaseWaterConsumptionPerHour_+",v.Water)})
            Scale(values,"(Value=\""+pair.Key+"\")",pair.Value,true);
        Scale(values,"(Value=\"BaseOxygenConsumedPerStaminaUsed_+%\")",v.Oxygen,false);
        Scale(values,"(Value=\"BaseFoodConsumedPerStaminaUsed_+%\")",v.Food,false);
        Scale(values,"(Value=\"BaseWaterConsumedPerStaminaUsed_+%\")",v.Water,false);
        // Recovery (post-birth wait) is kept only so old settings files load: the rest length is fixed inside the game.
        // A positive FertilizationRecoverySpeed lengthened it (Animal_Resting lifetime affector) and a negative one did nothing,
        // so the tool ends the rest live instead (animal tab button, REST request).
        bool tame=false;
        foreach(var pair in new[]{new KeyValuePair<string,int>("BaseTamedCreatureMaximumHealth_+%",v.TameHealth),new KeyValuePair<string,int>("BaseTamedCreatureMaximumStamina_+%",v.TameStamina),new KeyValuePair<string,int>("BaseTamedCreatureMeleeDamage_+%",v.TameDamage),new KeyValuePair<string,int>("BaseTamedCreaturePhysicalResistance_%",v.TameArmor),new KeyValuePair<string,int>("BaseTamedCreatureMovementSpeed_+%",v.TameSpeed),new KeyValuePair<string,int>("BaseTamedCreatureWeightCapacity_+%",v.TameWeight),new KeyValuePair<string,int>("BaseTamedCreatureFoodConsumption_+%",v.TameHunger),new KeyValuePair<string,int>("BaseTamedCreatureWaterConsumption_+%",v.TameHunger)}){
            // D_TamedCreatureModifiers passes these player stats to the player's tames (no DLC requirement on these rows)
            if(pair.Value==0)continue;string key="(Value=\""+pair.Key+"\")";values[key]=(values.ContainsKey(key)?Convert.ToInt32(values[key]):0)+pair.Value;tame=true;
        }
        if(tame||v.Health!=100||v.Weight!=100||v.Speed!=100||v.Oxygen!=100||v.Food!=100||v.Water!=100)result[Stats]=Json().Serialize(s);
        if(v.Stamina!=100){
            var a=Obj(Json().DeserializeObject(actions));int changed=0;
            foreach(var r in Rows(a)){if(((string)r["Name"]).StartsWith("Mount_"))continue;foreach(var key in new[]{"BeginActionCost","EndActionCost","PerSecondCost"})if(r.ContainsKey(key)){r[key]=Convert.ToDecimal(r[key])*v.Stamina/100m;changed++;}}
            if(changed==0)throw new Exception("스태미나 데이터가 바뀌었습니다.");result[Actions]=Json().Serialize(a);
        }
        if(v.Durability!=100){
            var it=Obj(Json().DeserializeObject(items));var gear=new HashSet<string>();
            foreach(var r in Rows(it))if(new[]{"ToolDamage","Armour","RangedWeaponData","FirearmData"}.Any(k=>Ref(r,k)!="None")){var name=Ref(r,"Durable");if(name!="None")gear.Add(name);}
            var d=Obj(Json().DeserializeObject(durable));var def=Obj(d["Defaults"]);int changed=0;
            foreach(var r in Rows(d))if(gear.Contains((string)r["Name"])){if(!r.ContainsKey("Max_Durability"))r["Max_Durability"]=def["Max_Durability"];Scale(r,"Max_Durability",v.Durability,true);changed++;}
            if(changed==0)throw new Exception("장비 내구도 데이터를 찾지 못했습니다.");result[Durable]=Json().Serialize(d);
        }
        if(v.Talent!=0){
            // The game sums TalentPointModifier over rows whose RequiredFlags the account has; a row with no flags always counts.
            if(talents==null)throw new Exception("재능 포인트 데이터를 읽지 못했습니다.");
            var t=Obj(Json().DeserializeObject(talents));var rows=((IEnumerable)t["Rows"]).Cast<object>().ToList();
            if(rows.Count==0||!Obj(rows[0]).ContainsKey("TalentPointModifier"))throw new Exception("재능 포인트 데이터가 바뀌었습니다.");
            if(rows.Select(Obj).Any(r=>(string)r["Name"]==TalentRow))throw new Exception("재능 포인트 데이터에 이미 같은 항목이 있습니다.");
            rows.Add(new Dictionary<string,object>{{"Name",TalentRow},{"TalentPointModifier",v.Talent},{"RequiredFlags",new object[0]}});
            t["Rows"]=rows;result[Talents]=Json().Serialize(t);
        }
        if(v.Gestation!=100||v.Growth!=100){
            // rows without their own value use the table default, so write the scaled default into those rows
            if(tames==null)throw new Exception("동물 데이터를 읽지 못했습니다.");
            var d=Obj(Json().DeserializeObject(tames));var def=Obj(d["Defaults"]);int changed=0;
            foreach(var pair in new[]{new KeyValuePair<string,int>("GestationPeriodSeconds",v.Gestation),new KeyValuePair<string,int>("TameDurationInSeconds",v.Growth)}){
                if(pair.Value==100)continue;if(!def.ContainsKey(pair.Key))throw new Exception("동물 데이터가 바뀌었습니다: "+pair.Key);
                foreach(var r in Rows(d)){if(!r.ContainsKey(pair.Key))r[pair.Key]=def[pair.Key];Scale(r,pair.Key,pair.Value,true);if(Convert.ToDecimal(r[pair.Key])<1)r[pair.Key]=1;changed++;}
                Scale(def,pair.Key,pair.Value,true);
            }
            if(changed==0)throw new Exception("동물 데이터를 찾지 못했습니다.");result[Tames]=Json().Serialize(d);
        }
        if(v.Solo==1){
            if(growth==null)throw new Exception("성장 데이터를 읽지 못했습니다.");
            var gr=Obj(Json().DeserializeObject(growth));var player=Rows(gr).SingleOrDefault(x=>(string)x["Name"]=="Player");
            if(player==null||!player.ContainsKey("TalentPointsPerLevel")||!player.ContainsKey("SoloPointsPerLevel"))throw new Exception("성장 데이터가 바뀌었습니다.");
            player["SoloPointsPerLevel"]=player["TalentPointsPerLevel"];result[Growth]=Json().Serialize(gr);
        }
        if(v.Genetics!=60){
            if(gameplay==null)throw new Exception("게임 설정 데이터를 읽지 못했습니다.");
            var gp=Obj(Json().DeserializeObject(gameplay));var cap=Rows(gp).SingleOrDefault(x=>(string)x["Name"]=="MaxGeneticCombination");
            if(cap==null)throw new Exception("유전 능력치 상한 항목이 바뀌었습니다.");
            cap["FloatValue"]=v.Genetics;result[Gameplay]=Json().Serialize(gp);
        }
        return result;
    }
    static void Owned(string target,TuneRecord record,string game){if(File.Exists(target)&&(record==null||!string.Equals(record.Game,game,StringComparison.OrdinalIgnoreCase)||Hash(target)!=record.ModHash))throw new Exception("기존 조절 파일이 변경되어 덮어쓰지 않았습니다.");}
    public static string Apply(string game,TuneValues values,string repak,Action guard=null){
        values.Validate();game=Path.GetFullPath(game);if(guard==null)guard=Stopped;
        Directory.CreateDirectory(StateDir);
        using(var writeLock=new FileStream(Path.Combine(StateDir,"tuning.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None)){
            guard();string data=Path.Combine(game,"Icarus/Content/Data/data.pak"),mods=Path.GetFullPath(Path.Combine(game,"Icarus","Content","Paks","mods")),target=Path.Combine(mods,ModName),recordPath=RecordPath(game);
            if(!File.Exists(data))throw new Exception("Icarus 게임 폴더를 확인해 주세요.");
            var old=ReadRecord(game);Owned(target,old,game);string dataHash=Hash(data);
            string stage=Path.Combine(StateDir,"build",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(stage);
            var tables=Transform(ReadTable(repak,data,Stats),ReadTable(repak,data,Actions),ReadTable(repak,data,Durable),ReadTable(repak,data,"Items/D_ItemsStatic.json"),values.Talent!=0?ReadTable(repak,data,Talents):null,values.Gestation!=100||values.Growth!=100?ReadTable(repak,data,Tames):null,values.Solo==1?ReadTable(repak,data,Growth):null,values.Genetics!=60?ReadTable(repak,data,Gameplay):null,values);
            if(Directory.Exists(mods))foreach(var pak in Directory.GetFiles(mods,"*.pak",SearchOption.AllDirectories)){
                // our own PAK is the one being replaced, never a conflict (compare normalized paths)
                if(string.Equals(Path.GetFullPath(pak),Path.GetFullPath(target),StringComparison.OrdinalIgnoreCase))continue;
                string listing=Run(repak,"list --strip-prefix "+Q(MountOf(repak,pak))+" "+Q(pak));
                if(tables.Keys.Any(k=>listing.IndexOf(k,StringComparison.OrdinalIgnoreCase)>=0))throw new Exception("다른 모드와 설정이 겹칩니다: "+Path.GetFileName(pak));
            }
            string packed=Path.Combine(stage,ModName);
            if(tables.Count>0){
                string input=Path.Combine(stage,"input");Directory.CreateDirectory(input);
                foreach(var p in tables){var f=Path.Combine(input,p.Key);Directory.CreateDirectory(Path.GetDirectoryName(f));File.WriteAllText(f,p.Value,Utf8);}
                Run(repak,"pack "+Q(input)+" "+Q(packed)+" --mount-point "+Q(Mount)+" --version V11");
                foreach(var p in tables)if(ReadTable(repak,packed,p.Key).Trim()!=p.Value.Trim())throw new Exception("설정 파일 검증에 실패했습니다.");
            }
            guard();Owned(target,old,game);if(Hash(data)!=dataHash)throw new Exception("게임이 업데이트되었습니다. 다시 적용해 주세요.");
            string backup=Path.Combine(StateDir,"backups",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8));Directory.CreateDirectory(backup);
            bool existed=File.Exists(target);if(existed)File.Copy(target,Path.Combine(backup,ModName));if(File.Exists(recordPath))File.Copy(recordPath,Path.Combine(backup,"record.json"));
            Directory.CreateDirectory(mods);guard();
            try{
                if(tables.Count==0)File.Delete(target);
                else{File.Copy(packed,target+".new",true);if(File.Exists(target))File.Replace(target+".new",target,null);else File.Move(target+".new",target);}
                Atomic(recordPath,Json().Serialize(new TuneRecord{Game=game,DataHash=dataHash,ModHash=tables.Count==0?null:Hash(target),Values=values,Time=DateTime.UtcNow.ToString("o")}));
            }catch{
                if(existed)File.Copy(Path.Combine(backup,ModName),target,true);else File.Delete(target);
                if(File.Exists(Path.Combine(backup,"record.json")))File.Copy(Path.Combine(backup,"record.json"),recordPath,true);else File.Delete(recordPath);
                throw;
            }
            return tables.Count==0?"기본값으로 복원했습니다. 다음 게임 실행부터 적용됩니다.":"설정 파일을 적용했습니다. 게임을 새로 실행해 확인하세요.";
        }
    }
}
