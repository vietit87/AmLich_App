using System;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class StartupLink {
 const string Run=@"Software\Microsoft\Windows\CurrentVersion\Run";
 const string Approved=@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
 const string Name="AmLich_App";
 static string Command {get{return "\""+Application.ExecutablePath+"\" --khoidong";}}
 public static bool Disabled(){
   using(var key=Registry.CurrentUser.OpenSubKey(Approved)){
     var bytes=key==null?null:key.GetValue(Name) as byte[];
     return bytes!=null&&bytes.Length>0&&(bytes[0]&1)!=0;
   }
 }
 public static void Set(bool on){
   using(var key=Registry.CurrentUser.CreateSubKey(Run)){
     if(on)key.SetValue(Name,Command);else key.DeleteValue(Name,false);
     key.DeleteValue("AmLichViet",false);
   }
   using(var key=Registry.CurrentUser.OpenSubKey(Approved,true)){if(key!=null)key.DeleteValue(Name,false);}
 }
 public static void Migrate(){
   if(Data.Get("KhoiDong","0")!="1")return;
   using(var key=Registry.CurrentUser.CreateSubKey(Run)){
     if(!String.Equals(key.GetValue(Name) as string,Command,StringComparison.OrdinalIgnoreCase))key.SetValue(Name,Command);
     key.DeleteValue("AmLichViet",false);
   }
 }
}
