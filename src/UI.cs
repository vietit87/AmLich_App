using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Threading;
using System.Runtime.InteropServices;
[assembly:System.Reflection.AssemblyVersion("1.0.7.0")]
[assembly:System.Reflection.AssemblyProduct("Âm Lịch")]
[assembly:System.Reflection.AssemblyTitle("Âm Lịch")]
[assembly:System.Reflection.AssemblyFileVersion("1.0.7.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("1.0.7")]
partial class Window:Form {
 Grid grid=new Grid(); Panel left=new Panel();FlowLayoutPanel right=new FlowLayoutPanel(),nav=new FlowLayoutPanel(),foot=new FlowLayoutPanel();
 Label secondClock=new Label(); TimeZoneInfo secondZone;
 Label legend=new Label();
 Label clock=new Label(),sub=new Label(),month=new Label(),quote=new WordLabel{MaxLines=2},soon=new WordLabel(),miniLabel=new Label();
 Button weather=new Button();NotifyIcon tray=new NotifyIcon();ToolTip tips=new ToolTip();string pane="",pending="";bool mini,quitting;Rectangle normal;DateTime last=DateTime.Now,shownDate,lastTip=DateTime.Now;int shift;string[] quotes;
 Form tipCard;System.Windows.Forms.Timer tipTimer;
 System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer(),due=new System.Windows.Forms.Timer();Icon icon;
 [DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr h);
 [DllImport("psapi.dll")]static extern bool EmptyWorkingSet(IntPtr h);
 static EventWaitHandle signal; RegisteredWaitHandle listener;
 [STAThread]static void Main(){bool own;using(var mutex=new Mutex(true,"Local\\AmLichAppViet",out own)){signal=new EventWaitHandle(false,EventResetMode.AutoReset,"Local\\AmLichAppMo");if(!own){signal.Set();return;}Data.InitStorage();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Window());}}
 Button B(Control parent,string title,Action action){var b=new Button{Text=title,AutoSize=true,FlatStyle=FlatStyle.Flat,Height=30};b.FlatAppearance.BorderSize=0;if(parent==nav){b.AutoSize=false;b.Width=title=="Hôm nay"?105:41;}b.Click+=(s,e)=>{try{action();}catch(Exception ex){Note(ex.Message);}};parent.Controls.Add(b);ButtonIcon(b,title);return b;}
 void Put(Control c,int x,int y,int w,int h){left.Controls.Add(c);c.SetBounds(x,y,w,h);}
 public Window(){Data.LoadConfig();StartupLink.Migrate();Data.Reload();Reminders.Load();quotes=Quotes();Text="AmLich_App v1.0.7";Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);Font=new Font("Segoe UI",10);if(Array.IndexOf(Environment.GetCommandLineArgs(),"--khoidong")>=0)Shown+=(s,e)=>HideTray();FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;ClientSize=new Size(568,630);AutoScroll=true;StartPosition=FormStartPosition.CenterScreen;
 Controls.Add(left);left.SetBounds(0,0,568,630);Put(clock,22,11,540,43);clock.Font=new Font("Segoe UI",21,FontStyle.Bold);Put(sub,24,58,526,25);Put(secondClock,366,58,185,25);secondClock.TextAlign=ContentAlignment.TopRight;secondClock.Visible=false;ButtonIcon(weather,"thời tiết");Put(weather,19,85,485,31);weather.FlatStyle=FlatStyle.Flat;weather.FlatAppearance.BorderSize=0;weather.TextAlign=ContentAlignment.MiddleLeft;weather.Click+=(s,e)=>Open("Thời tiết");var wCycle=B(left,"⟳",()=>RefreshWeather());wCycle.AutoSize=false;wCycle.SetBounds(508,85,40,31);wCycle.BringToFront();
 Put(nav,15,123,540,36);nav.Font=new Font(Font,FontStyle.Bold);B(nav,"«",()=>MoveMonth(-12));B(nav,"‹",()=>MoveMonth(-1));month.Width=160;month.Height=30;month.TextAlign=ContentAlignment.MiddleCenter;nav.Controls.Add(month);B(nav,"›",()=>MoveMonth(1));B(nav,"»",()=>MoveMonth(12));B(nav,"Hôm nay",()=>Pick(DateTime.Today,false));
 Put(grid,16,163,536,277);grid.Pick=d=>Pick(d,true);grid.ScrollMonth=MoveMonth;Put(legend,17,440,530,19);legend.Font=new Font(Font.FontFamily,8,FontStyle.Italic);legend.UseCompatibleTextRendering=false;legend.Text="Gạch chân ngày âm: ngày thập trai";Put(quote,20,460,480,42);var cycle=B(left,"⟳",()=>{var nextQuotes=Quotes();bool changed=quotes==null||!nextQuotes.SequenceEqual(quotes);quotes=nextQuotes;if(changed)quoteOrder.Clear();Quote();});cycle.AutoSize=false;cycle.SetBounds(508,448,40,30);cycle.BringToFront();soon.Font=new Font(Font.FontFamily,9);Put(soon,20,503,528,79);Put(foot,12,590,550,40);foreach(string item in new[]{"Cài đặt","Nhắc nhở","Giỗ/Sinh nhật/Lễ hội","Hiển thị Windows"}){string k=item;B(foot,k,()=>Open(k));}
 Controls.Add(right);right.SetBounds(568,0,358,568);right.Padding=new Padding(12);right.FlowDirection=FlowDirection.TopDown;right.WrapContents=false;right.AutoScroll=true;right.Visible=false;Controls.Add(miniLabel);miniLabel.Dock=DockStyle.Fill;miniLabel.TextAlign=ContentAlignment.MiddleCenter;miniLabel.Visible=false;miniLabel.Click+=(s,e)=>Mini(false);
 tray.ContextMenuStrip=new ContextMenuStrip();tray.ContextMenuStrip.Items.Add("Mở",null,(s,e)=>Reveal());tray.ContextMenuStrip.Items.Add("Nhắc nhở",null,(s,e)=>{Reveal();Open("Nhắc nhở",true);});tray.ContextMenuStrip.Items.Add("Thoát",null,(s,e)=>{quitting=true;Close();});tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left){if(Visible)HideTray();else Reveal();}};tray.BalloonTipClicked+=(s,e)=>{Reveal();Open("Nhắc nhở",true);};
 timer.Tick+=(s,e)=>Tick();due.Tick+=(s,e)=>Check();FormClosing+=(s,e)=>{if(!quitting&&e.CloseReason==CloseReason.UserClosing&&Data.Get("ThuKhay","1")=="1"){e.Cancel=true;HideTray();}Save();};FormClosed+=(s,e)=>{StopRing();if(tipCard!=null){tipCard.Dispose();tipCard=null;}if(tipTimer!=null){tipTimer.Dispose();tipTimer=null;}tray.Dispose();if(icon!=null)icon.Dispose();listener.Unregister(null);};
 Shown+=(s,e)=>{listener=ThreadPool.RegisterWaitForSingleObject(signal,(o,t)=>BeginInvoke((Action)Reveal),null,-1,false);int x,y;if(int.TryParse(Data.Get("X",""),out x)&&int.TryParse(Data.Get("Y",""),out y)&&Screen.AllScreens.Any(a=>a.WorkingArea.Contains(x,y)))Location=new Point(x,y);Theme();RefreshView();Tick();Check();var savedPane=Data.Get("Vung","");Open(Data.Get("ChiLich","0")=="1"?"":savedPane=="Giỗ / sinh nhật"?"Giỗ/Sinh nhật/Lễ hội":savedPane,true);if(Data.Get("Mini","0")=="1")Mini(true);RefreshWeather();TrimMemory(true);};Microsoft.Win32.SystemEvents.PowerModeChanged+=(s,e)=>{if(IsHandleCreated)BeginInvoke((Action)Check);};Microsoft.Win32.SystemEvents.TimeChanged+=(s,e)=>{if(IsHandleCreated)BeginInvoke((Action)Check);};
 KeyPreview=true;KeyDown+=(s,e)=>{if(pane!=""&&pane!="Chi tiết ngày")return;var d=grid.Selected;switch(e.KeyCode){case Keys.Home:d=DateTime.Today;break;case Keys.Left:d=d.AddDays(-1);break;case Keys.Right:d=d.AddDays(1);break;case Keys.Up:d=d.AddDays(-7);break;case Keys.Down:d=d.AddDays(7);break;case Keys.PageUp:d=d.AddMonths(-1);break;case Keys.PageDown:d=d.AddMonths(1);break;default:return;}Pick(d,false);e.Handled=true;};}
 void Save(){var r=mini?normal:Bounds;Data.C["X"]=r.X.ToString();Data.C["Y"]=r.Y.ToString();Data.C["Vung"]=pane;Data.C["Mini"]=mini?"1":"0";Data.C["LanCuoi"]=DateTime.Now.ToString("o");Data.Config();}
 void Theme(){legend.Visible=Data.Get("ThapTrai","1")=="1";bool dark=Data.Get("Sang","0")=="0";BackColor=dark?Color.FromArgb(26,39,48):Color.WhiteSmoke;ForeColor=dark?Color.WhiteSmoke:Color.FromArgb(25,55,56);quote.ForeColor=dark?Color.LightSkyBlue:Color.FromArgb(24,92,133);nav.ForeColor=dark?Color.LightSkyBlue:Color.RoyalBlue;grid.BackColor=BackColor;grid.ForeColor=ForeColor;TopMost=mini||Data.Get("Ghim","0")=="1";}
 protected override void WndProc(ref Message m){if(m.Msg==0x10&&!quitting&&Data.Get("ThuKhay","1")=="1"&&IsHandleCreated){HideTray();return;}base.WndProc(ref m);}
 void TrimMemory(bool collect){if(collect){GC.Collect(GC.MaxGeneration,GCCollectionMode.Optimized,false);GC.WaitForPendingFinalizers();}using(var p=System.Diagnostics.Process.GetCurrentProcess())EmptyWorkingSet(p.Handle);}
 void HideTray(){Hide();Save();quotes=null;quoteOrder.Clear();TrimMemory(true);}
 void Reveal(){if(quotes==null)quotes=Quotes();Show();if(mini)Mini(false);WindowState=FormWindowState.Normal;Tick();RefreshView();Check();Activate();TrimMemory(true);}
 void Mini(bool on){if(on==mini)return;if(on)normal=Bounds;mini=on;left.Visible=!on;right.Visible=!on&&pane!="";miniLabel.Visible=on;ShowInTaskbar=!on;FormBorderStyle=on?FormBorderStyle.None:FormBorderStyle.FixedSingle;AutoScroll=!on;TopMost=on||Data.Get("Ghim","0")=="1";if(on){ClientSize=new Size(205,34);AnchorMini();miniLabel.BringToFront();}else Bounds=normal;Save();}
 void AnchorMini(){var screen=Screen.FromRectangle(normal);var a=screen.WorkingArea;int x=a.Right-Width,y=a.Bottom-Height;if(a.Top>screen.Bounds.Top)y=a.Top;if(a.Left>screen.Bounds.Left)x=a.Left;Location=new Point(x,y);}
 void MoveMonth(int m){Pick(grid.Selected.AddMonths(m),false);}void Pick(DateTime d,bool detail){if(d.Year<1900||d.Year>2100)return;grid.Selected=d;RefreshView();if(detail||pane=="Chi tiết ngày")Open("Chi tiết ngày",true);}
 string[] Quotes(){
   string local=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"CauNoiHay.txt");
   string extra=File.Exists(local)?File.ReadAllText(local):Data.Read("CauNoiHay.txt");
   var list=(extra+"\n"+Data.Embedded("CauNoiHay.txt")).Split('\n').Select(s=>s.Trim()).Where(s=>s!=""&&!s.StartsWith("#")).Distinct().ToArray();
   try{File.WriteAllText(local,string.Join(Environment.NewLine,list),System.Text.Encoding.UTF8);}catch{Data.Save("CauNoiHay.txt",string.Join(Environment.NewLine,list));}
   return list;
 }
 readonly HashSet<string> folkQuotes=new HashSet<string>(Data.Embedded("CauNoiHay.txt").Split('\n').Select(x=>x.Trim()).Where(x=>x.Length>0&&!x.Contains(" — ")));
 readonly Random randomQuote=new Random();
 readonly Queue<int> quoteOrder=new Queue<int>();
 int quoteIndex; string previousQuote="";
 void Quote(){
   if(quotes==null||quotes.Length==0)return;
   if(quoteOrder.Count==0){
     var idx=Enumerable.Range(0,quotes.Length).ToArray();
     for(int i=idx.Length-1;i>0;i--){int j=randomQuote.Next(i+1);int tmp=idx[i];idx[i]=idx[j];idx[j]=tmp;}
     if(idx.Length>1&&quotes[idx[0]]==previousQuote){int tmp=idx[0];idx[0]=idx[1];idx[1]=tmp;}
     foreach(int k in idx)quoteOrder.Enqueue(k);
   }
   quoteIndex++;
   previousQuote=quotes[quoteOrder.Dequeue()];string value=previousQuote.Replace(" | ",Environment.NewLine);
   int tag=value.LastIndexOf(" — ",StringComparison.Ordinal);
   if(tag>=0&&new[]{"ca dao","tục ngữ","thành ngữ","dân gian"}.Contains(value.Substring(tag+3).Trim().ToLowerInvariant()))value=value.Substring(0,tag)+" - Dân gian";
   else if(tag<0&&folkQuotes.Contains(previousQuote))value+=" - Dân gian";
   quote.Text=value;tips.SetToolTip(quote,((WordLabel)quote).TooltipText());
 }

 string DayEvents(DateTime d){var l=CalendarVN.Get(d);return string.Join(" • ",Data.For(d,l).Select(x=>x.Name).Concat(Reminders.List.Where(a=>a.Match(d,l)).Select(a=>a.Name)));}
 System.Collections.Generic.IEnumerable<string> Upcoming(DateTime date){
   var lunar=CalendarVN.Get(date);
   var events=Data.For(date,lunar).Select(e=>new {e.Name,IsLunar=e.Calendar=="AL"})
     .Concat(Reminders.List.Where(a=>a.Match(date,lunar)).Select(a=>new {a.Name,IsLunar=a.Kind=="Âm"}));
   foreach(var e in events)yield return (date==DateTime.Today?"Hôm nay • ":"")+e.Name+" • "+(e.IsLunar?lunar+" âm lịch ("+date.ToString("dd/MM")+" dương lịch)":date.ToString("dd/MM")+" dương lịch");
 }
 static string DisplayTime(DateTime time,bool seconds,bool twelve){
   return time.ToString((twelve?"hh":"HH")+(seconds?":mm:ss":":mm"),CultureInfo.InvariantCulture)+(twelve?(time.Hour<12?" SA":" CH"):"");
 }
 void Header(){
   var now=DateTime.Now;
   bool seconds=Data.Get("GioGiay","0")=="1",twelve=Data.Get("Gio12","0")=="1";
   clock.Text=DisplayTime(now,seconds,twelve)+"   "+grid.Selected.ToString("dddd, dd/MM/yyyy",new CultureInfo("vi-VN"));
   bool show=Data.Get("GioThuHai","0")=="1";secondClock.Visible=show;
   if(show){
     string id=Data.Get("MuiGioHai","UTC");
     if(secondZone==null||secondZone.Id!=id){try{secondZone=TimeZoneInfo.FindSystemTimeZoneById(id);}catch(TimeZoneNotFoundException){secondZone=TimeZoneInfo.Utc;}catch(InvalidTimeZoneException){secondZone=TimeZoneInfo.Utc;}tips.SetToolTip(secondClock,secondZone.DisplayName);}
     var other=TimeZoneInfo.ConvertTime(DateTimeOffset.Now,secondZone);
     secondClock.Text="UTC"+other.ToString("zzz")+"  "+DisplayTime(other.DateTime,seconds,twelve);
     int rightEdge=secondClock.Right;
     int width=secondClock.GetPreferredSize(Size.Empty).Width+4;
     secondClock.SetBounds(rightEdge-width,sub.Top,width,sub.Height);
     sub.Width=Math.Max(1,secondClock.Left-sub.Left-4);
   }else sub.Width=secondClock.Right-sub.Left;
 }

 void RefreshView(){grid.LoadMonth();Header();var d=grid.Selected;var l=CalendarVN.Get(d);sub.Text="Tuần "+Grid.Week(d)+"   •   Tháng "+d.Month+"   •   Âm lịch "+l+"/"+l.year+" "+CalendarVN.YearName(l.year);month.Text="Tháng "+d.Month+" / "+d.Year;weather.Text=Data.Get("BanTin","☁   Chọn địa điểm để xem thời tiết   ▾");if(quoteIndex==0)Quote();soon.Text="Sắp tới"+Environment.NewLine+string.Join(Environment.NewLine,Enumerable.Range(0,45).SelectMany(i=>Upcoming(DateTime.Today.AddDays(i))).Take(2));tips.SetToolTip(soon,soon.Text);}
 void ShowMiniTip(DateTime now){
   if(tipCard!=null){tipCard.Dispose();tipCard=null;}
   if(tipTimer!=null){tipTimer.Stop();tipTimer.Dispose();tipTimer=null;}
   var l=CalendarVN.Get(now.Date);
   string text=now.ToString("dd/MM/yyyy")+" • Âm lịch "+l+" • "+CalendarVN.YearName(l.year);
   var card=new Form{FormBorderStyle=FormBorderStyle.None,ShowInTaskbar=false,TopMost=true,StartPosition=FormStartPosition.Manual,BackColor=Color.FromArgb(24,24,28),ForeColor=Color.White,Font=new Font("Segoe UI",10)};
   var lbl=new Label{Text=text,AutoSize=true,ForeColor=Color.White,BackColor=Color.Transparent,Padding=new Padding(14,7,14,7)};
   card.Controls.Add(lbl);
   var sz=lbl.GetPreferredSize(Size.Empty);
   card.ClientSize=sz;
   card.Paint+=(s,e)=>{using(var pen=new Pen(Color.FromArgb(75,75,82)))e.Graphics.DrawRectangle(pen,0,0,card.Width-1,card.Height-1);};
   var work=Screen.PrimaryScreen.WorkingArea;
   card.Location=new Point(work.Right-card.Width-8,work.Bottom-card.Height-8);
   lbl.Click+=(s,e)=>{if(tipCard!=null){tipCard.Dispose();tipCard=null;}if(tipTimer!=null){tipTimer.Stop();tipTimer.Dispose();tipTimer=null;}if(!Visible)TrimMemory(false);};
   tipCard=card;
   tipTimer=new System.Windows.Forms.Timer{Interval=5000};
   tipTimer.Tick+=(s,e)=>{if(tipCard!=null){tipCard.Dispose();tipCard=null;}if(tipTimer!=null){tipTimer.Stop();tipTimer.Dispose();tipTimer=null;}if(!Visible)TrimMemory(false);};
   card.Show();
   tipTimer.Start();
   TrimMemory(true);
 }
 void Tick(){var n=DateTime.Now;if(shownDate!=n.Date){if(grid.Selected==shownDate)grid.Selected=n.Date;shownDate=n.Date;RefreshView();UpdateIcon();}if((n-lastTip).TotalMinutes>=30){lastTip=n;ShowMiniTip(n);}if(Visible)Header();if(mini)AnchorMini();timer.Interval=Math.Max(100,(Data.Get("GioGiay","0")=="1"?1000:60000-n.Second*1000)-n.Millisecond);timer.Start();}
 void UpdateIcon(){var d=DateTime.Today;var l=CalendarVN.Get(d);miniLabel.Text="Âm lịch "+l+" • "+CalendarVN.YearName(l.year);using(var bmp=new Bitmap(32,32))using(var g=Graphics.FromImage(bmp))using(var f=new Font("Segoe UI",15,FontStyle.Bold)){g.Clear(Color.Teal);TextRenderer.DrawText(g,(Data.Get("KhayDuong","0")=="1"?d.Day:l.day).ToString(),f,new Rectangle(0,0,32,32),Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);IntPtr h=bmp.GetHicon();using(var ic=Icon.FromHandle(h)){var old=icon;icon=(Icon)ic.Clone();tray.Icon=icon;if(old!=null)old.Dispose();}DestroyIcon(h);}var t=d.ToString("dd/MM/yyyy")+" • "+miniLabel.Text+" "+DayEvents(d);tray.Text=t.Substring(0,Math.Min(63,t.Length));tray.Visible=true;}
 void Check(){due.Stop();var now=DateTime.Now;var times=Reminders.Times(now.Date).ToList();var hits=times.Where(a=>a.Item1>last&&a.Item1<=now).ToList();hits.AddRange(deferred.Where(a=>a.Item1<=now));deferred.RemoveAll(a=>a.Item1<=now);
 if(hits.Any()){
   string message=string.Join(" • ",hits.Select(a=>a.Item2));
   pending=alertCard==null?message:pending+" • "+message;
   audible=alertCard!=null||hits.Any(a=>a.Item3);
   if(audible)Ring(hits.Max(a=>a.Item1));else tray.ShowBalloonTip(10000,"Đến giờ nhắc",pending,ToolTipIcon.Info);
   if(pane=="Nhắc nhở")Open(pane,true);}last=now;var next=times.Select(a=>a.Item1).Concat(deferred.Select(a=>a.Item1).Concat(new[]{now.Date.AddDays(1)})).Where(t=>t>now).Min();due.Interval=Math.Max(50,(int)(next-now).TotalMilliseconds+50);due.Start();}
}



