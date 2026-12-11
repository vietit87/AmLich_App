using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
public class Alarm {
 public string Name,Kind,Repeat; public DateTime Date; public TimeSpan Time; public bool On,Sound,Leap;
 public override string ToString(){return (On?"● ":"○ ")+Name+"   "+Date.ToString("dd/MM/yyyy")+" "+Kind+"   "+Time.ToString(@"hh\:mm")+"   "+Repeat;}
 public string Line(){return string.Join("|",Name,Kind,Date.ToString("dd/MM/yyyy"),Time.ToString(@"hh\:mm"),Repeat,On?"1":"0",Sound?"1":"0",Leap?"1":"0");}
 public static Alarm From(string line){var p=line.Trim().Split('|');DateTime date; TimeSpan time;if(p.Length<7 || !DateTime.TryParseExact(p[2],"dd/MM/yyyy",CultureInfo.InvariantCulture,DateTimeStyles.None,out date)|| !TimeSpan.TryParseExact(p[3],@"hh\:mm",CultureInfo.InvariantCulture,out time))return null;return new Alarm{Name=p[0],Kind=p[1],Date=date,Time=time,Repeat=p[4],On=p[5]=="1",Sound=p[6]=="1",Leap=p.Length>7 && p[7]=="1"};}
 public bool Match(DateTime d,Lunar l){
 if(!On)return false;if(Repeat=="Hằng ngày")return true;
 bool al=Kind=="Âm";int day=al?l.day:d.Day,month=al?l.month:d.Month,year=al?l.year:d.Year;
 if(day!=Date.Day && !(al && Date.Day==30 && day==29 && CalendarVN.Get(d.AddDays(1)).day==1))return false;
 if(Repeat=="Hằng tháng")return true;
 return month==Date.Month && (!al || l.leapMonth==Leap) && (Repeat=="Hằng năm" || year==Date.Year);}
}
public static class Reminders {
 public static List<Alarm> List=new List<Alarm>();
 public static void Load(){List=Data.Read("BaoThuc.txt").Split('\n').Select(Alarm.From).Where(a=>a!=null).ToList();}
 public static void Save(){Data.Save("BaoThuc.txt",string.Join("\r\n",List.Select(a=>a.Line())));}
 public static IEnumerable<Tuple<DateTime,string,bool>> Times(DateTime day){
 var l=CalendarVN.Get(day);
 foreach(var a in List.Where(a=>a.Match(day,l)))yield return Tuple.Create(day+a.Time,a.Name,a.Sound);
 if(Data.Get("NhacGiaDinh","0")=="1"){int ahead;TimeSpan t;if(!int.TryParse(Data.Get("Truoc","0"),out ahead) || ahead<0 || ahead>7)ahead=0;if(!TimeSpan.TryParse(Data.Get("GioNhac","06:00"),out t) || t<TimeSpan.Zero || t>=TimeSpan.FromDays(1))t=TimeSpan.FromHours(6);
 var d=day.AddDays(ahead);foreach(var e in Data.For(d,CalendarVN.Get(d)).Where(e=>e.Personal))yield return Tuple.Create(day+t,e.Name,Data.Get("AmBao","1")=="1");}}
}
