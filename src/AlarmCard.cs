using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
partial class Window {
 Form alertCard;Label alertTime,alertMessage;Timer bell;AlarmVolume alertVolume;
 bool audible;
 readonly List<Tuple<DateTime,string,bool>> deferred=new List<Tuple<DateTime,string,bool>>();
 void Ring(DateTime time){
   if(alertCard==null){
     alertCard=new Form{FormBorderStyle=FormBorderStyle.None,TopMost=true,ShowInTaskbar=false,StartPosition=FormStartPosition.Manual,ClientSize=new Size(400,200),BackColor=BackColor,ForeColor=ForeColor,Font=Font};
     var work=Screen.FromControl(this).WorkingArea;alertCard.Location=new Point(work.Right-alertCard.Width-10,work.Bottom-alertCard.Height-10);
     alertTime=new Label{Bounds=new Rectangle(14,7,372,45),Font=new Font(Font.FontFamily,24,FontStyle.Bold),TextAlign=ContentAlignment.MiddleCenter};
     var body=new Panel{Bounds=new Rectangle(12,54,376,87),AutoScroll=true};
     alertMessage=new Label{AutoSize=true,MaximumSize=new Size(350,0),Font=new Font(Font.FontFamily,15,FontStyle.Bold),TextAlign=ContentAlignment.MiddleCenter,UseMnemonic=false};
     EventHandler centerMessage=(s,e)=>{alertMessage.Location=new Point(Math.Max(0,(body.ClientSize.Width-alertMessage.Width)/2),Math.Max(0,(body.ClientSize.Height-alertMessage.Height)/2));};
     alertMessage.SizeChanged+=centerMessage;body.ClientSizeChanged+=centerMessage;
     body.Controls.Add(alertMessage);alertCard.Controls.AddRange(new Control[]{alertTime,body});
     int x=8;
     foreach(int delay in new[]{0,5,10}){
       int minutes=delay;int w=delay==0?68:150;
       var button=new Button{Bounds=new Rectangle(x,151,w,40),Text=delay==0?"Tắt":"Tạm hoãn "+delay+" phút",FlatStyle=FlatStyle.Flat};
       ButtonIcon(button,button.Text);button.Click+=(s,e)=>Respond(minutes);alertCard.Controls.Add(button);x+=w+6;
     }
     alertCard.FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
     alertVolume=new AlarmVolume();alertVolume.Start(AlarmLevel());
     PlayAlarm();
   }
   alertTime.Text=time.ToString("HH:mm");alertMessage.Text=pending;if(!alertCard.Visible)alertCard.Show();
 }
 void StopRing(){
   if(alarmPlayer!=null){alarmPlayer.Stop();alarmPlayer.Dispose();alarmPlayer=null;}
   if(bell!=null){bell.Stop();bell.Dispose();bell=null;}
   if(alertVolume!=null){alertVolume.Dispose();alertVolume=null;}
   if(alertCard!=null){alertCard.Dispose();alertCard=null;}
 }
 void Respond(int minutes){
   if(minutes>0&&pending.Length>0)deferred.Add(Tuple.Create(DateTime.Now.AddMinutes(minutes),pending,audible));
   StopRing();pending="";audible=false;Check();if(pane=="Nhắc nhở")Open(pane,true);
 }
}
