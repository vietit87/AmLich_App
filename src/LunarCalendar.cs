// GPL-3.0-only. Port từ mod của A hiệp Ba vì. Thuật toán Hồ Ngọc Đức.
using System;
public struct Lunar { public int day,month,year; public bool leapMonth; public override string ToString(){return day+"/"+month+(leapMonth?"N":"");}}
public static class CalendarVN {
const double kPi=Math.PI,kVietnamTimeZone=7; static int IntFloor(double v){return (int)Math.Floor(v);}
public static int JulianDayFromDate(int day, int month, int year) {
    int a = (14 - month) / 12;
    int y = year + 4800 - a;
    int m = month + 12 * a - 3;
    int jd = day + (153 * m + 2) / 5 + 365 * y + y / 4 - y / 100 + y / 400 - 32045;
    if (jd < 2299161) {
        jd = day + (153 * m + 2) / 5 + 365 * y + y / 4 - 32083;
    }
    return jd;
}

public static int NewMoonDay(int k, double timeZone) {
    double t = k / 1236.85;
    double t2 = t * t;
    double t3 = t2 * t;
    double dr = kPi / 180.0;
    double jd1 = 2415020.75933 + 29.53058868 * k + 0.0001178 * t2 -
                 0.000000155 * t3;
    jd1 += 0.00033 * Math.Sin((166.56 + 132.87 * t - 0.009173 * t2) * dr);
    double m = 359.2242 + 29.10535608 * k - 0.0000333 * t2 - 0.00000347 * t3;
    double mPrime = 306.0253 + 385.81691806 * k + 0.0107306 * t2 + 0.00001236 * t3;
    double f = 21.2964 + 390.67050646 * k - 0.0016528 * t2 - 0.00000239 * t3;
    double c1 = (0.1734 - 0.000393 * t) * Math.Sin(m * dr) +
                0.0021 * Math.Sin(2 * dr * m) - 0.4068 * Math.Sin(mPrime * dr) +
                0.0161 * Math.Sin(2 * dr * mPrime) - 0.0004 * Math.Sin(3 * dr * mPrime) +
                0.0104 * Math.Sin(2 * dr * f) - 0.0051 * Math.Sin(dr * (m + mPrime)) -
                0.0074 * Math.Sin(dr * (m - mPrime)) + 0.0004 * Math.Sin(dr * (2 * f + m)) -
                0.0004 * Math.Sin(dr * (2 * f - m)) - 0.0006 * Math.Sin(dr * (2 * f + mPrime)) +
                0.0010 * Math.Sin(dr * (2 * f - mPrime)) + 0.0005 * Math.Sin(dr * (2 * mPrime + m));
    double deltaT = t < -11
        ? 0.001 + 0.000839 * t + 0.0002261 * t2 - 0.00000845 * t3 - 0.000000081 * t * t3
        : -0.000278 + 0.000265 * t + 0.000262 * t2;
    return IntFloor(jd1 + c1 - deltaT + 0.5 + timeZone / 24.0);
}

public static int SunLongitudeSector(int dayNumber, double timeZone) {
    double t = (dayNumber - 2451545.5 - timeZone / 24.0) / 36525.0;
    double t2 = t * t;
    double dr = kPi / 180.0;
    double m = 357.52910 + 35999.05030 * t - 0.0001559 * t2 - 0.00000048 * t * t2;
    double l0 = 280.46645 + 36000.76983 * t + 0.0003032 * t2;
    double delta = (1.914600 - 0.004817 * t - 0.000014 * t2) * Math.Sin(dr * m);
    delta += (0.019993 - 0.000101 * t) * Math.Sin(2 * dr * m) + 0.000290 * Math.Sin(3 * dr * m);
    double longitude = (l0 + delta) * dr;
    longitude -= kPi * 2 * IntFloor(longitude / (kPi * 2));
    return IntFloor(longitude / kPi * 6);
}

public static int LunarMonth11(int year, double timeZone) {
    int off = JulianDayFromDate(31, 12, year) - 2415021;
    int k = IntFloor(off / 29.530588853);
    int nm = NewMoonDay(k, timeZone);
    if (SunLongitudeSector(nm, timeZone) >= 9) {
        nm = NewMoonDay(k - 1, timeZone);
    }
    return nm;
}

public static int LeapMonthOffset(int a11, double timeZone) {
    int k = IntFloor(0.5 + (a11 - 2415021.076998695) / 29.530588853);
    int last = 0;
    int i = 1;
    int arc = SunLongitudeSector(NewMoonDay(k + i, timeZone), timeZone);
    do {
        last = arc;
        ++i;
        arc = SunLongitudeSector(NewMoonDay(k + i, timeZone), timeZone);
    } while (arc != last && i < 14);
    return i - 1;
}

public static bool VietnameseLunarDate(int dayNumber, int solarYear,
                         out Lunar lunar) {
    lunar = new Lunar();
    int k = IntFloor((dayNumber - 2415021.076998695) / 29.530588853);
    int monthStart = NewMoonDay(k + 1, kVietnamTimeZone);
    if (monthStart > dayNumber) {
        monthStart = NewMoonDay(k, kVietnamTimeZone);
    }
    int a11 = LunarMonth11(solarYear, kVietnamTimeZone);
    int b11 = a11;
    bool beforeLunarMonth11 = a11 >= monthStart;
    if (beforeLunarMonth11) {
        a11 = LunarMonth11(solarYear - 1, kVietnamTimeZone);
    } else {
        b11 = LunarMonth11(solarYear + 1, kVietnamTimeZone);
    }
    lunar.day = dayNumber - monthStart + 1;
    int diff = IntFloor((monthStart - a11) / 29.0);
    lunar.month = diff + 11;
    lunar.year = beforeLunarMonth11 ? solarYear : solarYear + 1;
    if (b11 - a11 > 365) {
        int leapOff = LeapMonthOffset(a11, kVietnamTimeZone);
        if (diff >= leapOff) {
            lunar.month = diff + 10;
        }
        if (diff == leapOff) {
            lunar.leapMonth = true;
        }
    }
    if (lunar.month > 12) {
        lunar.month -= 12;
    }
    if (lunar.month >= 11 && diff < 4) {
        lunar.year--;
    }
    return lunar.day >= 1 && lunar.day <= 30 && lunar.month >= 1 &&
           lunar.month <= 12 && lunar.year >= 1;
}

public static double SunLongitudeDegrees(double dayNumber, double timeZone) {
    double t = (dayNumber - 2451545.5 - timeZone / 24.0) / 36525.0;
    double t2 = t * t;
    double dr = kPi / 180.0;
    double m = 357.52910 + 35999.05030 * t - 0.0001559 * t2 - 0.00000048 * t * t2;
    double l0 = 280.46645 + 36000.76983 * t + 0.0003032 * t2;
    double delta = (1.914600 - 0.004817 * t - 0.000014 * t2) * Math.Sin(dr * m);
    delta += (0.019993 - 0.000101 * t) * Math.Sin(2 * dr * m) + 0.000290 * Math.Sin(3 * dr * m);
    double longitude = ((l0 + delta) % 360.0);
    return longitude < 0 ? longitude + 360.0 : longitude;
}

public static readonly string[] kHeavenlyStems={"Giáp","Ất","Bính","Đinh","Mậu","Kỷ","Canh","Tân","Nhâm","Quý"};
public static readonly string[] kEarthlyBranches={"Tý","Sửu","Dần","Mão","Thìn","Tỵ","Ngọ","Mùi","Thân","Dậu","Tuất","Hợi"};
public static readonly string[] kAuspiciousHours={"110100101100","001101001011","110011010010","101100110100","001011001101","010010110011"};
public static readonly string[] kTrucInfo={"Kiến","Xuất hành, khai trương, nhậm chức, cầu tài, cưới hỏi","Động thổ, đào giếng, an táng, mở kho","Trừ","Tế lễ, cầu an, dọn dẹp, chữa bệnh, giải hạn","Khai trương lớn, cưới hỏi, đi xa, ký kết","Mãn","Cầu tài, cầu phúc, tế lễ, mở kho, xuất hành","Kiện tụng, nhậm chức, chữa bệnh, an táng","Bình","Sửa nhà, sửa đường, giao thiệp, việc thường ngày","Đào mương, khởi công lớn, kiện tụng","Định","Cưới hỏi, nhập học, mua bán, ký kết, nhập trạch","Kiện tụng, xuất hành xa, chữa bệnh","Chấp","Xây dựng, sửa chữa, tuyển người, trồng cây","Xuất hành, dọn nhà, mở kho, khai trương","Phá","Phá dỡ nhà cũ, chữa bệnh, dọn dẹp","Cưới hỏi, khai trương, ký kết, xuất hành, việc lớn","Nguy","Tế lễ, cầu an, việc nhỏ","Leo cao, đi thuyền, xuất hành, việc lớn","Thành","Khai trương, cưới hỏi, nhập học, xây dựng, ký kết, nhập trạch","Kiện tụng, tranh chấp","Thu","Thu nợ, nhập kho, mua hàng, cầu tài","Khai trương, xuất hành, an táng, chữa bệnh","Khai","Khai trương, cưới hỏi, xuất hành, nhập học, làm nhà","An táng, chặt cây, đào đất","Bế","Đắp đê, lấp hố, xây tường, an táng","Khai trương, xuất hành, nhậm chức, cưới hỏi, chữa mắt"};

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
 string s="Âm lịch "+l+"/"+l.year+" • "+YearName(l.year)+"\r\nNgày "+kHeavenlyStems[(jd+9)%10]+" "+kEarthlyBranches[b]+" • Tháng "+kHeavenlyStems[(l.year*12+l.month+3)%10]+" "+kEarthlyBranches[(l.month+1)%12]+"\r\nTrực "+kTrucInfo[t]+"\r\nNên: "+kTrucInfo[t+1]+"\r\nKiêng: "+kTrucInfo[t+2];
 for(int j=0;j<2;j++){s+=j==0?"\r\nGiờ hoàng đạo: ":"\r\nGiờ hắc đạo: ";for(int i=0;i<12;i++)if(kAuspiciousHours[b%6][i]==(j==0?'1':'0'))s+=kEarthlyBranches[i]+" "+((2*i+23)%24)+"–"+((2*i+1)%24)+"h  ";}return s;}
}