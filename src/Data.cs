using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.IO.Compression;
public class Entry {
 public string Name, Calendar; public int Day,Month; public bool Paid,Buddhist,Local,Personal,Last;
 public bool Matches(DateTime d,Lunar l,bool last){
 if(Calendar=="DL")return d.Month==Month && d.Day==Day;
 return !l.leapMonth && l.month==Month && (Last?last:l.day==Day || Personal && Day==30 && last);
 }
}
public static class Data {
 public static string Root=AppDomain.CurrentDomain.BaseDirectory;
 public static void InitStorage(){
   try{using(var probe=new FileStream(PathOf(Guid.NewGuid()+".tmp"),FileMode.CreateNew,FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose)){}}
   catch(UnauthorizedAccessException){UseLocal();}catch(IOException){UseLocal();}
 }
 static void UseLocal(){Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AmLich_App");Directory.CreateDirectory(Root);}
 public static string Embedded(string name){using(var stream=typeof(Data).Assembly.GetManifestResourceStream(name)){if(stream==null)return "";using(var reader=new StreamReader(stream))return reader.ReadToEnd();}}
 public static string PathOf(string s){return Path.Combine(Root,s);}
 public static string Read(string s){return File.Exists(PathOf(s))?File.ReadAllText(PathOf(s)):Embedded(s);}
 public static void Save(string s,string val){string p=PathOf(s),tmp=p+".tmp";File.WriteAllText(tmp,val,System.Text.Encoding.UTF8);if(File.Exists(p))File.Replace(tmp,p,null);else File.Move(tmp,p);}
 public static Dictionary<string,string> C=new Dictionary<string,string>();
 public static string Get(string k,string fallback){string v;return C.TryGetValue(k,out v)?v:fallback;}
 public static void LoadConfig(){C.Clear();foreach(string row in Read("Cauhinh.txt").Split('\n')){int i=row.IndexOf('=');if(i>0 && !row.StartsWith("#"))C[row.Substring(0,i).Trim()]=row.Substring(i+1).Trim();}}
 public static void Config(){Save("Cauhinh.txt","# Cấu hình Âm lịch • 1 = bật, 0 = tắt\r\n"+string.Join("\r\n",C.Select(k=>k.Key+"="+k.Value)));}
 public static List<Entry> Items=new List<Entry>();
 public static Dictionary<DateTime,string> Extra=new Dictionary<DateTime,string>();
 public static List<Entry> Parse(string raw,bool memorial,bool lunar,List<string> errors){
 var list=new List<Entry>();int n=0;
 foreach(string row in raw.Split('\n')){n++;string s=row.Trim().TrimStart('-','–','—').Trim();if(s=="" || Regex.IsMatch(s,@"^tháng\s+(?:[1-9]|1[0-2])\s*[:;]?$",RegexOptions.IgnoreCase))continue;
 var m=Regex.Match(s,@"^(\d{1,2}(?:\s*,\s*\d{1,2})*)\s*/\s*(\d{1,2})\s*(?:\((ÂL|DL)\))?\s*[:;–-]\s*(.+)$",RegexOptions.IgnoreCase);
 int month=m.Success?int.Parse(m.Groups[2].Value):0;
 bool al=memorial || (m.Groups[3].Success?m.Groups[3].Value.ToUpperInvariant()=="ÂL":lunar);
 if(month<1 || month>12){errors.Add("Dòng "+n+": "+s);continue;}
 var days=m.Groups[1].Value.Split(',').Select(int.Parse).ToArray();
 if(days.Any(d=>d<1 || d>(al?30:DateTime.DaysInMonth(2000,month)))){errors.Add("Dòng "+n+": "+s);continue;}
 foreach(int day in days)list.Add(new Entry{Name=m.Groups[4].Value.Trim(),Calendar=al?"AL":"DL",Day=day,Month=month,Personal=true});}
 return list;}
 public static List<Entry> Festivals(string raw,List<string> errors){var entries=Parse(raw,false,false,errors);if(entries.Any(e=>e.Calendar!="DL"))errors.Add("Lễ hội dùng ngày dương lịch.");return entries.Where(e=>e.Calendar=="DL").ToList();}
 public static void Reload(){
 Items.Clear();Extra.Clear();foreach(string row in (Read("NgayLe.txt")+"\n"+Embedded("NgayLe.txt")).Split('\n').Select(line=>line.Trim()).Distinct()){var p=row.Trim().Split('|');if(p.Length<3)continue;var dm=p[1].Split('/');int m,d=0;if(dm.Length!=2 || !int.TryParse(dm[1],out m) || (dm[0]!="cuoi" && !int.TryParse(dm[0],out d)))continue;
 Items.Add(new Entry{Name=p[2],Calendar=p[0],Day=d,Month=m,Last=dm[0]=="cuoi",Paid=p.Contains("nghi=1"),Buddhist=p.Contains("phatgiao=1"),Local=p.Contains("phobien=0")});}
 foreach(string row in Read("NghiBu.txt").Split('\n')){DateTime d;var p=row.Trim().Split('|');if(p.Length>1 && DateTime.TryParseExact(p[0],"d/M/yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None,out d))Extra[d]=p[1];}
 var err=new List<string>();foreach(var festival in Festivals(Read("LeHoi.txt"),err)){festival.Personal=false;Items.Add(festival);}Items.AddRange(Parse(Read("Gio.txt"),true,true,err));Items.AddRange(Parse(Read("SinhNhat.txt"),false,Get("SinhNhatAm","0")=="1",err));}
 public static List<Entry> For(DateTime d,Lunar l){bool last=l.day>=29 && CalendarVN.Get(d.AddDays(1)).day==1;var a=Items.Where(e=>(!e.Buddhist||Get("PhatGiao","0")=="1") && (!e.Local || Get("LeHoi","0")=="1") && e.Matches(d,l,last)).ToList();if(Extra.ContainsKey(d))a.Add(new Entry{Name=Extra[d],Paid=true});return a;}
 public static readonly string[] Files={"Cauhinh.txt","LeHoi.txt","Gio.txt","SinhNhat.txt","BaoThuc.txt","NgayLe.txt","NghiBu.txt","CauNoiHay.txt","DiaDanh.json"};
 public static string Backup(string prefix){Directory.CreateDirectory(PathOf("SaoLuu"));string file=PathOf("SaoLuu\\"+prefix+"_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".zip");using(var z=ZipFile.Open(file,ZipArchiveMode.Create)){foreach(var name in Files)if(File.Exists(PathOf(name)))z.CreateEntryFromFile(PathOf(name),name);}return file;}
 public static void Restore(string file){var content=new Dictionary<string,string>();using(var z=ZipFile.OpenRead(file)){foreach(var e in z.Entries.Where(e=>Files.Contains(e.FullName))){using(var reader=new StreamReader(e.Open()))content.Add(e.FullName,reader.ReadToEnd());}}if(content.Count==0)throw new InvalidDataException("Bản sao lưu không chứa dữ liệu lịch.");Backup("TruocKhiKhoiPhuc");foreach(var p in content)Save(p.Key,p.Value);LoadConfig();Reload();}
}
