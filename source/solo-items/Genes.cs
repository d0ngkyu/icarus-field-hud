using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

// Genetics page of the animal tab (single-player tool only): read or set the 7 genetic values
// of the animal nearest the player, live, through genes.txt.
public partial class ItemTool {
    public const int GeneMax=100;
    public static readonly string[] GeneNames={"VIR 체력","FIT 스태미나","PHY 힘·무게","REF 이동 속도","TGH 방어","ADP 온도 적응","INS 본능(생산·짐칸)"};
    int[] geneValues=new int[7];string genesId="",genesAnimal="";
    public static string GenesRequest(string cmd,int[] values){
        string id=Guid.NewGuid().ToString("N")+"|"+DateTimeOffset.UtcNow.ToUnixTimeSeconds()+"|";
        if(cmd=="READ")return id+"READ";
        if(cmd!="SET")throw new Exception("알 수 없는 요청입니다.");
        if(values==null||values.Length!=7||values.Any(v=>v<0||v>GeneMax))throw new Exception("유전 수치는 0~"+GeneMax+"입니다.");
        return id+"SET|"+string.Join(",",values);
    }
    public static int[] ParseGenes(string text,string id,out string animal){
        animal=null;var p=(text??"").Trim().Split('|');
        if(p.Length!=3||p[0]!=id)return null;
        var v=p[2].Split(',');if(v.Length!=7)return null;
        var r=new int[7];for(int i=0;i<7;i++){int n;if(!int.TryParse(v[i],out n))return null;r[i]=n;}
        animal=p[1];return r;
    }
    void SendGenes(string request){
        if(imagePreviewMode)throw new Exception("화면 확인 모드에서는 요청하지 않습니다.");
        string target=ModPath(game.Text);
        if(!File.Exists(Path.Combine(target,"enabled.txt")))throw new Exception("게임 종료 후 먼저 모드를 설치하세요.");
        string p=Path.Combine(target,"genes.txt");
        if(File.Exists(p))throw new Exception("앞 요청을 처리하는 중입니다. 잠시 뒤 다시 눌러 주세요.");
        File.WriteAllText(p+".tmp",request,Utf8);File.Move(p+".tmp",p);lastId=request.Split('|')[0];genesId=lastId;
    }
    void ReadGenesHere(){
        if(genesId=="")return;
        try{
            string file=Path.Combine(ModPath(game.Text),"genes-here.txt");if(!File.Exists(file))return;
            string animal;var v=ParseGenes(File.ReadAllText(file,Utf8),genesId,out animal);if(v==null)return;
            genesId="";genesAnimal=AnimalName(animal);
            for(int i=0;i<7;i++)geneValues[i]=Math.Max(0,Math.Min(GeneMax,v[i]));
            if(activeTab==8&&animalPage==2)ShowTab(8);
            message.Text=genesAnimal+" 유전 수치: 합계 "+v.Where(x=>x>0).Sum();
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    static string AnimalName(string fname){
        if(string.IsNullOrEmpty(fname))return "동물";
        var s=fname;if(s.StartsWith("BP_"))s=s.Substring(3);
        int c=s.IndexOf("_C_");if(c>0)s=s.Substring(0,c);
        return s.Replace("Mount_","").Replace("Tame_","").Replace("_"," ");
    }
    void ShowGenes(){
        PanelLabel("게임을 켠 채로, 바꿀 동물 바로 옆(15m 안)에 서서 누르세요. 가장 가까운 동물 한 마리만 바뀝니다.",26,66,925,24,10,false).ForeColor=muted;
        PanelButton("옆 동물 수치 불러오기",26,96,300,()=>{SendGenes(GenesRequest("READ",null));message.Text="가까운 동물 유전 수치를 읽는 중…";},true).Height=40;
        PanelLabel(genesAnimal==""?"아직 불러온 동물이 없습니다.":"불러온 동물: "+genesAnimal,346,104,600,28,11,true).ForeColor=genesAnimal==""?muted:gold;
        var boxes=new NumericUpDown[7];
        for(int i=0;i<7;i++){
            int col=i%2,row=i/2,x=26+col*470,y=150+row*52;
            PanelLabel(GeneNames[i],x,y+6,250,28,11,true);
            var box=new NumericUpDown{Minimum=0,Maximum=GeneMax,Value=geneValues[i],Font=Ui(12),BackColor=Color.FromArgb(32,42,53),ForeColor=ForeColor,AccessibleName=GeneNames[i]};
            box.SetBounds(x+260,y+2,110,34);tuningPanel.Controls.Add(box);int n=i;box.ValueChanged+=(o,e)=>geneValues[n]=(int)box.Value;boxes[i]=box;
        }
        var sum=PanelLabel("",496,306,300,28,11,true);sum.ForeColor=gold;
        Action showSum=()=>sum.Text="합계 "+geneValues.Sum();showSum();foreach(var b in boxes)b.ValueChanged+=(o,e)=>showSum();
        PanelButton("모두 20",26,350,150,()=>{foreach(var b in boxes)b.Value=20;});
        PanelButton("모두 50",186,350,150,()=>{foreach(var b in boxes)b.Value=50;});
        var apply=PanelButton("옆 동물에 적용",730,344,224,()=>{SendGenes(GenesRequest("SET",geneValues.ToArray()));message.Text="유전 수치를 바꾸는 중…";},true);apply.Height=44;
        PanelLabel("수치 하나 0~100 · 게임이 합계 상한으로 다시 깎을 수 있음 · 바뀐 수치는 저장되며 되돌리기 어려움",26,398,910,18,9,false).ForeColor=muted;
    }
    static void GenesTest(){
        if(!System.Text.RegularExpressions.Regex.IsMatch(GenesRequest("READ",null),@"^[a-f0-9]{32}\|\d+\|READ$"))throw new Exception("Genes read");
        if(!GenesRequest("SET",new[]{1,2,3,4,5,6,100}).EndsWith("|SET|1,2,3,4,5,6,100"))throw new Exception("Genes set");
        foreach(var bad in new[]{new[]{1,2,3},new[]{0,0,0,0,0,0,101},new[]{-1,0,0,0,0,0,0}}){bool x=false;try{GenesRequest("SET",bad);}catch{x=true;}if(!x)throw new Exception("Genes range");}
        string animal;var v=ParseGenes("abc|BP_Mount_Moa_C_123|1,2,3,4,5,6,7\n","abc",out animal);
        if(v==null||v[6]!=7||AnimalName(animal)!="Moa")throw new Exception("Genes parse "+AnimalName(animal));
        if(ParseGenes("zzz|x|1,2,3,4,5,6,7","abc",out animal)!=null)throw new Exception("Genes id");
    }
}
