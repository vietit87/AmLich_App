using System;
using System.IO;
using System.Globalization;
class Test {
 static void Main(string[] args){
 int count=0,errors=0;
 foreach(string line in File.ReadAllLines(args[0])){
 string[] pair=line.Split('|');DateTime d=DateTime.ParseExact(pair[0],"d/M/yyyy",CultureInfo.InvariantCulture);
 var l=CalendarVN.Get(d);if(l+"/"+l.year!=pair[1] || CalendarVN.Solar(l.day,l.month,l.year,l.leapMonth)!=d){Console.WriteLine(line+" => "+l+"/"+l.year);errors++;}count++;}
 Console.WriteLine("Doi chieu: "+(count-errors)+"/"+count); Environment.ExitCode=errors;
 }
}
