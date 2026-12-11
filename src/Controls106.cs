using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Linq;
using System.Media;
partial class Window {
 static string Symbol(string t){
   if(t.StartsWith("« ")||t.StartsWith("⌃ "))return "\uE72B";
   if(t=="Nghe")return "\uE768";
   if(t=="Cài đặt")return "\uE713";
   if(t.StartsWith("Giỗ")||t=="Hôm nay")return "\uE787";
   if(t.StartsWith("Nhắc")||t.StartsWith("+ Nhắc"))return "\uEA8F";
   if(t=="Hiển thị Windows"||t.Contains("mini"))return "\uE7F4";
   if(t.Contains("thời tiết"))return "\uE753";
   if(t.StartsWith("Tạm hoãn"))return "\uE823";
   if(t.StartsWith("Tắt"))return "\uE711";
   if(t.StartsWith("Xóa")||t.Contains("xác nhận"))return "\uE74D";
   if(t.StartsWith("Lưu")||t.StartsWith("Sao lưu"))return "\uE74E";
   if(t.StartsWith("Khôi phục"))return "\uE777";
   if(t.StartsWith("Chép"))return "\uE8C8";
   if(t.StartsWith("Tải"))return "\uE896";
   if(t.StartsWith("Xem"))return "\uE890";
   if(t.StartsWith("Nhập"))return "\uE8B5";
   if(t.StartsWith("Tạo"))return "\uE710";
   if(t.StartsWith("Thu"))return "\uE921";
   return "\uE838";
 }
 static void ButtonIcon(Button b,string title){
   if(title.Length==1)return; // Navigation arrows and refresh already use symbols.
   Action draw=()=>{
     var image=new Bitmap(16,16);
     using(var g=Graphics.FromImage(image))using(var font=new Font("Segoe MDL2 Assets",14,GraphicsUnit.Pixel))
       TextRenderer.DrawText(g,Symbol(title),font,new Rectangle(0,0,16,16),b.ForeColor,TextFormatFlags.NoPadding|TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
     var old=b.Image;b.Image=image;if(old!=null)old.Dispose();
   };
   b.TextImageRelation=TextImageRelation.ImageBeforeText;draw();b.ForeColorChanged+=(s,e)=>draw();b.Disposed+=(s,e)=>{if(b.Image!=null)b.Image.Dispose();};
 }
 static string MediaFolder {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"Media");}}
 static int AlarmLevel(){int level;return int.TryParse(Data.Get("AmLuongBao","80"),out level)?Math.Max(0,Math.Min(100,level)):80;}
 void SoundSettings(){
   L("Âm báo Windows");string[] wav=Directory.Exists(MediaFolder)?Directory.GetFiles(MediaFolder,"*.wav").Select(Path.GetFileName).OrderBy(x=>x).ToArray():new string[0];
   var choice=C(new[]{"Âm mặc định Windows"}.Concat(wav).ToArray(),Data.Get("AmThanhBao",""));
   var row=new FlowLayoutPanel{AutoSize=true,WrapContents=false,Margin=Padding.Empty};
   right.Controls.Add(row);row.Controls.Add(choice);choice.Width=218;choice.DropDownWidth=295;
   var listen=B(row,"Nghe",()=>{
     if(alertCard!=null){Note("Hãy tắt hoặc tạm hoãn nhắc hẹn trước khi nghe thử.");return;}
     StopPreview();
     if(choice.SelectedIndex==0){SystemSounds.Asterisk.Play();return;}
     preview=new SoundPlayer(Path.Combine(MediaFolder,choice.Text));preview.Load();preview.Play();
   });
   listen.Disposed+=(s,e)=>StopPreview();
   choice.SelectedIndexChanged+=(s,e)=>{Data.C["AmThanhBao"]=choice.SelectedIndex>0?choice.Text:"";Data.Config();};
   L("Âm lượng khi nhắc (%)");var level=new NumericUpDown{Minimum=0,Maximum=100,Value=AlarmLevel(),Width=85};right.Controls.Add(level);
   level.ValueChanged+=(s,e)=>{Data.C["AmLuongBao"]=level.Value.ToString();Data.Config();};
 }
 SoundPlayer preview,alarmPlayer;
 void StopPreview(){if(preview!=null){preview.Stop();preview.Dispose();preview=null;}}
 void PlayAlarm(){
   StopPreview();
   string name=Data.Get("AmThanhBao","");
   if(name.Length>0&&Path.GetFileName(name)==name&&name.EndsWith(".wav",StringComparison.OrdinalIgnoreCase)){
     try{var path=Path.Combine(MediaFolder,name);if(File.Exists(path)){alarmPlayer=new SoundPlayer(path);alarmPlayer.Load();alarmPlayer.PlayLooping();return;}}
     catch(IOException){}catch(InvalidOperationException){}catch(TimeoutException){}
   }
   bell=new Timer{Interval=1200};bell.Tick+=(s,e)=>SystemSounds.Asterisk.Play();bell.Start();SystemSounds.Asterisk.Play();
 }
}
