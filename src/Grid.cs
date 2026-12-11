using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
public class Grid:Control {
 public DateTime Selected {get;set;} public DateTime Start;public Action<DateTime> Pick;public Action<int> ScrollMonth;
 Lunar[] lunar=new Lunar[42];string[] names=new string[42];bool[] paid=new bool[42];ToolTip tip=new ToolTip();int hover=-1;
 Font weekday=new Font("Segoe UI",10,FontStyle.Bold);
 Font number=new Font("Segoe UI",14,FontStyle.Bold),small=new Font("Segoe UI",9);
 public static bool FastDay(DateTime d,Lunar l){int n=l.day;return n==1||n==8||n==14||n==15||n==18||n==23||n==24||n>=28||(n==27&&CalendarVN.Get(d.AddDays(3)).day==1);}
 bool[] fasting=new bool[42];
 public Grid(){Selected=DateTime.Today;DoubleBuffered=true;TabStop=true;MouseWheel+=(s,e)=>ScrollMonth(e.Delta>0?-1:1);}
 public void LoadMonth(){var first=new DateTime(Selected.Year,Selected.Month,1);int offset=Data.Get("ChuNhat","0")=="1"?0:1;Start=first.AddDays(-(((int)first.DayOfWeek-offset+7)%7));
 for(int i=0;i<42;i++){var d=Start.AddDays(i);var l=lunar[i]=CalendarVN.Get(d);fasting[i]=Data.Get("ThapTrai","1")=="1"&&FastDay(d,l);var es=Data.For(d,l);paid[i]=es.Any(x=>x.Paid);names[i]=string.Join("\n",es.Select(x=>x.Name).Concat(Reminders.List.Where(a=>a.Match(d,l)).Select(a=>a.Name)));}Invalidate();}
 int Gutter{get{return Data.Get("SoTuan","0")=="1"?32:0;}}
 int W{get{return Math.Max(1,(Width-Gutter)/7);}} int H{get{return Math.Max(1,(Height-28)/6);}}
 int Cell(Point p){return p.Y<28 || p.X<Gutter || p.X>=Gutter+W*7 || p.Y>=28+H*6?-1:(p.Y-28)/H*7+(p.X-Gutter)/W;}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);int i=Cell(e.Location);if(i>=0)Pick(Start.AddDays(i));}
 protected override void OnMouseMove(MouseEventArgs e){int i=Cell(e.Location);if(i!=hover){hover=i;tip.SetToolTip(this,i<0?"":Start.AddDays(i).ToString("dd/MM/yyyy")+" • Âm "+lunar[i]+"/"+lunar[i].year+(fasting[i]?"\nNgày thập trai":"")+"\n"+names[i]);}}
 public static int Week(DateTime d){return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(d.AddDays(3-((int)d.DayOfWeek+6)%7),CalendarWeekRule.FirstFourDayWeek,DayOfWeek.Monday);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;var accent=BackColor.GetBrightness()<0.5?Color.Turquoise:Color.Teal;
 for(int i=0;i<42;i++){DateTime d=Start.AddDays(i);int x=Gutter+i%7*W,y=28+i/7*H;var r=new Rectangle(x+2,y+2,W-5,H-5);
 if(d.DayOfWeek==DayOfWeek.Saturday||d.DayOfWeek==DayOfWeek.Sunday)using(var bg=new SolidBrush(BackColor.GetBrightness()<0.5?Color.FromArgb(53,62,69):Color.Gainsboro))g.FillRectangle(bg,x,y,W,H);
 if(i<7)TextRenderer.DrawText(g,d.DayOfWeek==DayOfWeek.Sunday?"CN":"T"+((int)d.DayOfWeek+1),weekday,new Rectangle(x,0,W,28),BackColor.GetBrightness()<0.5?Color.Salmon:Color.Firebrick,TextFormatFlags.HorizontalCenter);
 if(i%7==0 && Gutter>0)TextRenderer.DrawText(g,Week(d).ToString(),small,new Point(0,y+8),accent);
 if(d==DateTime.Today)using(var brush=new SolidBrush(Color.FromArgb(64,15,150,145)))g.FillRectangle(brush,r);
 if(d==Selected)using(var pen=new Pen(accent,2))g.DrawRectangle(pen,r);
 Color color=paid[i]?(BackColor.GetBrightness()<0.5?Color.Salmon:Color.Firebrick):d.Month!=Selected.Month?Color.Gray:ForeColor;
 TextRenderer.DrawText(g,d.Day.ToString(),number,new Rectangle(x,y,W,H/2+5),color,TextFormatFlags.HorizontalCenter|TextFormatFlags.Top);
 var l=lunar[i];string label=Data.Get("AmRutGon","0")=="1" && l.day!=1?l.day.ToString():l.ToString();
 TextRenderer.DrawText(g,label,small,new Rectangle(x,y+H-17,W,17),l.day==1?accent:color,TextFormatFlags.HorizontalCenter);
 if(fasting[i]){int w=TextRenderer.MeasureText(g,label,small,Size.Empty,TextFormatFlags.NoPadding).Width;int mid=x+W/2;using(var pen=new Pen(BackColor.GetBrightness()<0.5?Color.LightGreen:Color.SeaGreen))g.DrawLine(pen,mid-w/2,y+H-2,mid+w/2,y+H-2);}
 if(!string.IsNullOrEmpty(names[i]))using(var b=new SolidBrush(accent))g.FillEllipse(b,x+W-13,y+6,5,5);
 }}
 protected override void Dispose(bool disposing){if(disposing){tip.Dispose();weekday.Dispose();small.Dispose();number.Dispose();}base.Dispose(disposing);}
}


