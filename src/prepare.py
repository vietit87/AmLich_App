from pathlib import Path
import re, zipfile, xml.etree.ElementTree as E
root=Path(__file__).resolve().parents[1]
src=root/'src'
dist=root/'dist'
mod=next((root/'Tham_khao'/'windhawk-vietnamese-calendar-lunar-amlich-pc').rglob('*.cpp')).read_text('utf-8-sig')
def block(a,b):
    return mod[mod.index(a):mod.index(b,mod.index(a))]
core=block('int JulianDayFromDate','int GetIsoWeek')+block('int NewMoonDay','struct VietnameseLunarDateInfo')+block('bool VietnameseLunarDate','struct VietnameseHoliday')+block('double SunLongitudeDegrees','struct DayAlmanac')
core=re.sub(r'^(int|double|bool) ',r'public static \1 ',core,flags=re.M).replace('std::sin','Math.Sin').replace('std::fmod(l0 + delta, 360.0)','((l0 + delta) % 360.0)').replace('VietnameseLunarDateInfo& lunar','out Lunar lunar').replace('    int k = IntFloor((dayNumber','    lunar = new Lunar();\n    int k = IntFloor((dayNumber').replace('const bool','bool')
tables=''
for key in ['kHeavenlyStems','kEarthlyBranches','kAuspiciousHours','kTrucInfo']:
    vals=re.findall(r'"([^"]+)"',mod.split(key+'[')[1].split('};')[0])
    tables+='public static readonly string[] '+key+'={'+','.join('"'+v+'"' for v in vals)+'};\n'
(src/'LunarCalendar.cs').write_text('// GPL-3.0-only. Port từ mod của A hiệp Ba vì. Thuật toán Hồ Ngọc Đức.\nusing System;\npublic struct Lunar { public int day,month,year; public bool leapMonth; public override string ToString(){return day+"/"+month+(leapMonth?"N":"");}}\npublic static class CalendarVN {\nconst double kPi=Math.PI,kVietnamTimeZone=7; static int IntFloor(double v){return (int)Math.Floor(v);}\n'+core+tables+'''
public static Lunar Get(DateTime d){Lunar l; VietnameseLunarDate(JulianDayFromDate(d.Day,d.Month,d.Year),d.Year,out l);return l;}
public static DateTime Solar(int day,int month,int year,bool leap){
    var start=new DateTime(year,1,1).AddDays((month-1)*29);
    for(int i=0;i<120;i++){var d=start.AddDays(i);var l=Get(d);if(l.year==year && l.month==month && l.day==day && l.leapMonth==leap)return d;}
    throw new ArgumentException("Ngày âm không tồn tại");}
public static string YearName(int y){return kHeavenlyStems[(y+6)%10]+" "+kEarthlyBranches[(y+8)%12];}
public static string Detail(DateTime d){
 var l=Get(d);int jd=JulianDayFromDate(d.Day,d.Month,d.Year), b=(jd+1)%12;
 int sector=(int)(((SunLongitudeDegrees(jd+1,7)+45)%360)/30);
 int t=3*((b-(sector+2)%12+12)%12);
 string s="Âm lịch "+l+"/"+l.year+" • "+YearName(l.year)+"\\r\\nNgày "+kHeavenlyStems[(jd+9)%10]+" "+kEarthlyBranches[b]+" • Tháng "+kHeavenlyStems[(l.year*12+l.month+3)%10]+" "+kEarthlyBranches[(l.month+1)%12]+"\\r\\nTrực "+kTrucInfo[t]+"\\r\\nNên: "+kTrucInfo[t+1]+"\\r\\nKiêng: "+kTrucInfo[t+2];
 for(int j=0;j<2;j++){s+=j==0?"\\r\\nGiờ hoàng đạo: ":"\\r\\nGiờ hắc đạo: ";for(int i=0;i<12;i++)if(kAuspiciousHours[b%6][i]==(j==0?'1':'0'))s+=kEarthlyBranches[i]+" "+((2*i+23)%24)+"–"+((2*i+1)%24)+"h  ";}return s;}
}''','utf-8-sig')
ns={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main'}
doc=E.fromstring(zipfile.ZipFile(next(root.glob('Ngày*.docx'))).read('word/document.xml'))
rows=[]; tests=[]; seen=set()
paid={'DL':{'1/1','30/4','1/5','27/7','1/9','2/9','24/11'},'AL':{'1/1','2/1','3/1','4/1','10/3','cuoi/12'}}
def holiday(kind,date,title):
    seen.add((kind,date))
    rows.append('|'.join([kind,date,title,'nghi='+str(int(date in paid[kind])),'phobien='+str(int('lễ hội' not in title.lower() or 'hội lim' in title.lower()))]))
for i,t in enumerate(doc.findall('.//w:tbl',ns)):
    for row in t.findall('w:tr',ns)[1:]:
        _,a,b,name=[''.join(c.itertext()).strip() for c in row.findall('w:tc',ns)]
        tests.append((b+'|'+a) if i else (a+'|'+b))
        date='/'.join(str(int(x)) for x in a.split('/')[:2])
        holiday(['DL','AL'][i],date,re.sub(r'\s+năm 2026\b','',name,flags=re.I))
for kind,dates in paid.items():
    for date in sorted(dates):
        if (kind,date) not in seen: holiday(kind,date,{'1/9':'Ngày nghỉ liền kề Quốc khánh','cuoi/12':'Tất niên','24/11':'Ngày Văn hóa Việt Nam'}.get(date,'Nghỉ Tết Nguyên đán'))
(dist/'NgayLe.txt').write_text('# Ngày nghỉ theo danh sách dự án. Có thể đổi DL|1/9 thành DL|3/9.\n'+'\n'.join(rows),'utf-8-sig')
(src/'CapNgay.txt').write_text('\n'.join(tests),'utf-8-sig')
print(len(tests),'cặp ngày')

