using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

// Game time tab (single-player tool only): jump to an hour, or change how fast the day passes.
public partial class ItemTool {
    public static string TimeRequest(string cmd,int value){
        if(cmd=="HOUR"&&(value<0||value>23))throw new Exception("시각은 0~23시입니다.");
        if(cmd=="SPEED"&&(value<25||value>400))throw new Exception("속도는 25~400%입니다.");
        if(cmd=="REST"&&value!=0)throw new Exception("잘못된 요청입니다.");
        if(cmd!="HOUR"&&cmd!="SPEED"&&cmd!="REST")throw new Exception("알 수 없는 요청입니다.");
        return Guid.NewGuid().ToString("N")+"|"+DateTimeOffset.UtcNow.ToUnixTimeSeconds()+"|"+cmd+"|"+value;
    }
    void SendTime(string request){
        if(imagePreviewMode)throw new Exception("화면 확인 모드에서는 요청하지 않습니다.");
        string target=ModPath(game.Text);
        if(!File.Exists(Path.Combine(target,"enabled.txt")))throw new Exception("게임 종료 후 먼저 모드를 설치하세요.");
        string p=Path.Combine(target,"time.txt");
        if(File.Exists(p))throw new Exception("앞 요청을 처리하는 중입니다. 잠시 뒤 다시 눌러 주세요.");
        File.WriteAllText(p+".tmp",request,Utf8);File.Move(p+".tmp",p);lastId=request.Split('|')[0];
    }
    void ShowGameTime(){
        PanelLabel("싱글 월드에서 게임을 켠 채로 누르면 바로 바뀝니다.",26,66,925,28,10,false).ForeColor=muted;
        PanelLabel("지금 시각 바꾸기",26,106,400,28,12,true);
        int[] hours={6,12,18,0};string[] hl={"아침 6시","낮 12시","저녁 6시","밤 12시"};
        for(int i=0;i<4;i++){int h=hours[i];string name=hl[i];var b=PanelButton(name,26+i*232,142,220,()=>{SendTime(TimeRequest("HOUR",h));message.Text=name+"(으)로 바꾸는 중…";},i==0);b.Height=44;}
        var hourBox=new NumericUpDown{Minimum=0,Maximum=23,Value=8,Font=Ui(12),BackColor=Color.FromArgb(32,42,53),ForeColor=ForeColor,AccessibleName="원하는 시각"};hourBox.SetBounds(26,198,90,34);tuningPanel.Controls.Add(hourBox);
        PanelLabel("시",122,202,40,28,12,false);
        PanelButton("이 시각으로",160,196,200,()=>{int h=(int)hourBox.Value;SendTime(TimeRequest("HOUR",h));message.Text=h+"시로 바꾸는 중…";});
        PanelLabel("시간 흐르는 속도",26,262,400,28,12,true);
        int[] speeds={50,100,200};string[] sl={"느리게 (하루 2배 길게)","기본","빠르게 (하루 절반)"};
        for(int i=0;i<3;i++){int v=speeds[i];string name=sl[i];var b=PanelButton(name,26+i*310,298,298,()=>{SendTime(TimeRequest("SPEED",v));message.Text="시간 속도 "+v+"%로 바꾸는 중…";});b.Height=44;}
        PanelLabel("속도는 월드에 완전히 들어간 뒤에만 눌러 주세요(5초 확인 후 적용). 로딩 중에는 거절합니다.\n게임을 다시 켜면 기본 속도로 돌아올 수 있어요.",26,360,925,48,10,false).ForeColor=muted;
    }
    static void TimeTest(){
        if(!System.Text.RegularExpressions.Regex.IsMatch(TimeRequest("HOUR",6),@"^[a-f0-9]{32}\|\d+\|HOUR\|6$"))throw new Exception("Time request");
        if(!TimeRequest("SPEED",200).EndsWith("|SPEED|200"))throw new Exception("Speed request");
        if(!TimeRequest("REST",0).EndsWith("|REST|0"))throw new Exception("Rest request");
        foreach(var bad in new[]{Tuple.Create("HOUR",24),Tuple.Create("SPEED",10),Tuple.Create("X",1),Tuple.Create("REST",1)}){bool x=false;try{TimeRequest(bad.Item1,bad.Item2);}catch{x=true;}if(!x)throw new Exception("Time range");}
    }
}
