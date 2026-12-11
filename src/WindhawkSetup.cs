using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
partial class Window {
 const string modId="vietcalendar-for-pc";
 string WindhawkExe(){
   string saved=Data.Get("WindhawkExe","");
   if(File.Exists(saved)&&Path.GetFileName(saved).Equals("windhawk.exe",StringComparison.OrdinalIgnoreCase))return saved;
   foreach(var p in Process.GetProcessesByName("windhawk"))using(p){try{if(p.MainModule!=null)return p.MainModule.FileName;}catch(System.ComponentModel.Win32Exception){}catch(InvalidOperationException){}}
   foreach(var root in new[]{Environment.SpecialFolder.ProgramFiles,Environment.SpecialFolder.ProgramFilesX86,Environment.SpecialFolder.LocalApplicationData}){
     string f=Path.Combine(Environment.GetFolderPath(root),"Windhawk","windhawk.exe");if(File.Exists(f))return f;
   }
   return null;
 }
 bool? ModEnabled(){
   foreach(var hive in new[]{RegistryHive.LocalMachine,RegistryHive.CurrentUser})
   foreach(var view in new[]{RegistryView.Registry64,RegistryView.Registry32})
   using(var root=RegistryKey.OpenBaseKey(hive,view))
   foreach(var id in new[]{modId,"local@"+modId})
   using(var key=root.OpenSubKey(@"SOFTWARE\Windhawk\Engine\Mods\"+id)){
     if(key!=null&&key.GetValue("LibraryFileName")!=null)return Convert.ToInt32(key.GetValue("Disabled",0))==0;
   }
   return null;
 }
 string ModSourceFile(){
   string folder=Data.PathOf("Windhawk");Directory.CreateDirectory(folder);
   string path=Path.Combine(folder,modId+".wh.cpp"),source=Data.Embedded("vietcalendar-for-pc.wh.cpp");
   if(File.Exists(path)&&File.ReadAllText(path)!=source)path=Path.Combine(folder,modId+"-v1.7.9-nhung.wh.cpp");
   if(!File.Exists(path))File.WriteAllText(path,source,System.Text.Encoding.UTF8);
   return path;
 }
 void WindhawkPanel(){
   L("1. Nếu chưa cài Windhawk, tải tại windhawk.net.");
   B(right,"Tải Windhawk",()=>Process.Start("https://windhawk.net/"));
   L("2. Bấm Mở Windhawk và Chép mã mod. Trong Windhawk, chọn Tạo Mod Mới. Bấm vào vùng mã, nhấn Ctrl+A rồi Ctrl+V.");
   B(right,"Mở Windhawk",()=>{var exe=WindhawkExe();if(exe!=null)Process.Start(exe);else Note("Chưa tìm thấy Windhawk. Hãy cài đặt hoặc chọn bản portable.");});
   B(right,"Chọn Windhawk portable…",()=>{using(var dlg=new OpenFileDialog{Filter="Windhawk|windhawk.exe"})if(dlg.ShowDialog()==DialogResult.OK){Data.C["WindhawkExe"]=dlg.FileName;Data.Config();Process.Start(dlg.FileName);}});
   L("Thư mục mã: Windhawk cạnh file EXE.");L(modId+".wh.cpp");
   B(right,"Chép mã mod",()=>{string path=ModSourceFile();Clipboard.SetText(File.ReadAllText(path));Note("Đã chép mã từ "+path);});
   B(right,"Mở thư mục chứa mã",()=>Process.Start("explorer.exe","/select,\""+ModSourceFile()+"\""));
   L("3. Bấm Biên dịch mod (Compile Mod). Khi thành công, chọn Thoát chế độ chỉnh sửa. Bật Lịch Âm Việt Nam Cho PC rồi bấm đồng hồ Windows để xem.");
 }
}
