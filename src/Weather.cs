using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

partial class Window {
 class Place {
   public string ma {get;set;} public string ma_tinh {get;set;} public string ten {get;set;} public string tinh {get;set;}
   public double lat {get;set;} public double lon {get;set;} public string SearchText;
   public override string ToString(){return string.IsNullOrEmpty(tinh)?ten:ten+", "+tinh;}
 }
 class PointInfo {
   public double lat,lon;public string name;
   public bool Valid {get{return lat>=6&&lat<=24&&lon>=101&&lon<=119;}}
   public string Lat {get{return lat.ToString("0.######",CultureInfo.InvariantCulture);}}
   public string Lon {get{return lon.ToString("0.######",CultureInfo.InvariantCulture);}}
 }
 class Area {public string id,ma,mahc,vido,kinhdo;}
 class SearchResult {public City[] results;}
 class City {public string name,country_code;public double latitude,longitude;}
 class Meteo {public Now current;public Days daily;}
 class Now {public double temperature_2m,relative_humidity_2m,wind_speed_10m;public int weather_code;}
 class Days {public string[] time; public double[] temperature_2m_min,temperature_2m_max;public int?[] precipitation_probability_max;}
 class Wa {public WaNow current;public WaDays forecast;}
 class WaNow {public double temp_c,temp_f,humidity,wind_kph;public Condition condition;}
 class Condition {public string text;}
 class WaDays {public WaDay[] forecastday;}
 class WaDay {public string date;public WaValues day;}
 class WaValues {public double mintemp_c,maxtemp_c,mintemp_f,maxtemp_f,daily_chance_of_rain;}
 class Bulletin {public string title,body;}
 static readonly HttpClient http=CreateWeatherClient();
 static HttpClient CreateWeatherClient(){
   if(System.Net.ServicePointManager.SecurityProtocol!=0)
     System.Net.ServicePointManager.SecurityProtocol|=System.Net.SecurityProtocolType.Tls12;
   var handler=new HttpClientHandler(); Uri proxy;
   if(Uri.TryCreate(Environment.GetEnvironmentVariable("HTTPS_PROXY"),UriKind.Absolute,out proxy)) handler.Proxy=new System.Net.WebProxy(proxy);
   var client=new HttpClient(handler){Timeout=TimeSpan.FromSeconds(12)};
   client.DefaultRequestHeaders.UserAgent.ParseAdd("AmLich-App/1.0");
   return client;
 }
 static readonly CultureInfo invariant=CultureInfo.InvariantCulture;
 Place[] places; int weatherRequest;
 static string Fold(string s){return string.Concat(s.ToLowerInvariant().Replace('đ','d').Normalize(NormalizationForm.FormD).Where(c=>CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark));}
 Place[] ReadPlaces(){
   var json=new JavaScriptSerializer();Place[] items;
   try{items=json.Deserialize<Place[]>(Data.Read("DiaDanh.json"));}catch(Exception){items=null;}
   if(items==null||items.Length==0)items=json.Deserialize<Place[]>(Data.Embedded("DiaDanh.json"));
   items=items.Where(p=>p!=null&&!string.IsNullOrWhiteSpace(p.ten)&&!string.IsNullOrWhiteSpace(p.ma)).ToArray();
   var builtIn=json.Deserialize<Place[]>(Data.Embedded("DiaDanh.json"));
   var local=items.GroupBy(item=>item.ma).ToDictionary(group=>group.Key,group=>group.First());
   foreach(var entry in builtIn){
     Place item;
     if(!local.TryGetValue(entry.ma,out item)){local.Add(entry.ma,entry);continue;}
     var point=new PointInfo{lat=item.lat,lon=item.lon};
     if(!point.Valid){item.lat=entry.lat;item.lon=entry.lon;}
   }
   items=local.Values.ToArray();
   foreach(var p in items)p.SearchText=Fold(p.ToString());return items;
 }
 static PointInfo Coordinates(string lat,string lon,string name){
   double x,y;if(!double.TryParse(lat,NumberStyles.Float,invariant,out x)||!double.TryParse(lon,NumberStyles.Float,invariant,out y))return null;
   var pt=new PointInfo{lat=x,lon=y,name=name};return pt.Valid?pt:null;
 }
 static async Task<Area[]> Areas(string endpoint,string id){
   using(var body=new FormUrlEncodedContent(new Dictionary<string,string>{{"id",id}}))
   using(var reply=await http.PostAsync("https://sapnhap.bando.com.vn/"+endpoint,body)){
     reply.EnsureSuccessStatusCode();return new JavaScriptSerializer().Deserialize<Area[]>(await reply.Content.ReadAsStringAsync());
   }
 }
 async Task<PointInfo> Locate(Place p){
   if(p.ma=="82")return new PointInfo{lat=10.35,lon=106.36,name="Mỹ Tho (điểm đại diện tỉnh Đồng Tháp)"};
   var known=new PointInfo{lat=p.lat,lon=p.lon,name=p.ToString()};if(known.Valid)return known;
   string cacheKey="ViTri"+p.ma;
   var cached=Data.Get(cacheKey,"").Split('|');if(cached.Length==2){var pt=Coordinates(cached[0],cached[1],p.ToString());if(pt!=null)return pt;}
   bool ward=!string.IsNullOrEmpty(p.tinh);string prov=ward?p.tinh:p.ten;
   try{
     var provinces=await Areas("pcotinh","0");
     var province=provinces.FirstOrDefault(a=>a.mahc!=null&&a.mahc.PadLeft(2,'0')==(ward?p.ma_tinh:p.ma));
     if(province!=null){
       if(ward)try{var wards=await Areas("ptracuu",province.id);var match=wards.FirstOrDefault(a=>a.ma!=null&&a.ma.PadLeft(5,'0')==p.ma);
         if(match!=null){var pt=Coordinates(match.vido,match.kinhdo,p.ToString());if(pt!=null){Data.C[cacheKey]=pt.Lat+"|"+pt.Lon;return pt;}}
       }catch(Exception){}
       var fallback=Coordinates(province.vido,province.kinhdo,prov);if(fallback!=null)return fallback;
     }
   }catch(Exception){}
   string query=System.Text.RegularExpressions.Regex.Replace(prov,@"^(Thành phố|Tỉnh)\s+","",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
   if(query=="Đồng Tháp")return new PointInfo{lat=10.35,lon=106.36,name="Khu vực Mỹ Tho, tỉnh Đồng Tháp (điểm đại diện cấp tỉnh)"};
   var result=await GetJson<SearchResult>("https://geocoding-api.open-meteo.com/v1/search?count=25&countryCode=VN&language=vi&name="+Uri.EscapeDataString(query));
   var city=(result.results??new City[0]).FirstOrDefault(c=>c.country_code=="VN"&&Fold(c.name)==Fold(query));if(city==null)throw new InvalidOperationException();
   return new PointInfo{lat=city.latitude,lon=city.longitude,name=prov+" (điểm đại diện)"};
 }
 static async Task<T> GetJson<T>(string url){return new JavaScriptSerializer().Deserialize<T>(await http.GetStringAsync(url));}
 static string Description(int code){if(code==0)return "Trời quang";if(code<=3)return "Có mây";if(code<=48)return "Sương mù";if(code<=57)return "Mưa phùn";if(code<=67)return "Mưa";if(code<=77)return "Tuyết";if(code<=82)return "Mưa rào";if(code<=86)return "Tuyết rào";return "Dông";}
 static async Task<Bulletin> FetchSource(bool secondary,PointInfo pt,bool fahrenheit,string key){
   string u=fahrenheit?" °F":" °C";var rows=new List<string>();string title;
   if(secondary){
     var w=await GetJson<Wa>("https://api.weatherapi.com/v1/forecast.json?days=3&lang=vi&key="+Uri.EscapeDataString(key)+"&q="+pt.Lat+","+pt.Lon);
     title=(fahrenheit?w.current.temp_f:w.current.temp_c)+u+" • "+w.current.condition.text;
     rows.Add("Độ ẩm "+w.current.humidity+"% • Gió "+w.current.wind_kph+" km/h");
     foreach(var day in w.forecast.forecastday)rows.Add(day.date+"   "+(fahrenheit?day.day.mintemp_f:day.day.mintemp_c)+"–"+(fahrenheit?day.day.maxtemp_f:day.day.maxtemp_c)+u+" • Mưa "+day.day.daily_chance_of_rain+"%");
   }else{
     var w=await GetJson<Meteo>("https://api.open-meteo.com/v1/forecast?latitude="+pt.Lat+"&longitude="+pt.Lon+"&timezone=Asia%2FHo_Chi_Minh&forecast_days=5&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code&daily=temperature_2m_min,temperature_2m_max,precipitation_probability_max&temperature_unit="+(fahrenheit?"fahrenheit":"celsius"));
     title=w.current.temperature_2m+u+" • "+Description(w.current.weather_code);
     rows.Add("Độ ẩm "+w.current.relative_humidity_2m+"% • Gió "+w.current.wind_speed_10m+" km/h");
     for(int i=0;i<w.daily.time.Length;i++)rows.Add(w.daily.time[i]+"   "+w.daily.temperature_2m_min[i]+"–"+w.daily.temperature_2m_max[i]+u+" • Mưa "+w.daily.precipitation_probability_max[i]+"%");
   }
   return new Bulletin{title=title,body=string.Join("|",rows)};
 }
 async Task<Bulletin> GetBulletin(bool secondary,PointInfo pt,bool fahrenheit,string key){
   if(secondary&&string.IsNullOrWhiteSpace(key))return new Bulletin{body="Chưa có khóa WeatherAPI.com."};
   try{return await FetchSource(secondary,pt,fahrenheit,key);}catch(Exception){return new Bulletin{body="Chưa lấy được bản tin. Kiểm tra kết nối"+(secondary?" hoặc khóa API.":".")};}
 }
 static async Task<Bulletin> CaoLanh(bool fahrenheit){
   string html=await http.GetStringAsync("https://www.nchmf.gov.vn/kttv/vi-VN/1/cao-lanh-dong-thap-w22.html");
   string plain=System.Net.WebUtility.HtmlDecode(System.Text.RegularExpressions.Regex.Replace(html,"<[^>]+>"," "));
   var match=System.Text.RegularExpressions.Regex.Match(plain,@"Thời tiết hiện tại\s+Cập nhật\s*:\s*(\d{1,2})h\s*(\d{0,2})\s+(\d{1,2}/\d{1,2}/\d{4})\s+Nhiệt độ\s*:\s*(-?\d+(?:[.,]\d+)?)\s*°\s*C",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
   if(!match.Success)return null;
   DateTime when;if(!DateTime.TryParseExact(match.Groups[3].Value,"d/M/yyyy",invariant,DateTimeStyles.None,out when))return null;
   when=when.AddHours(int.Parse(match.Groups[1].Value)).AddMinutes(match.Groups[2].Length==0?0:int.Parse(match.Groups[2].Value));
   TimeSpan age=DateTime.UtcNow.AddHours(7)-when;if(age.TotalHours>24||age.TotalHours<0)return null;
   double c=double.Parse(match.Groups[4].Value.Replace(',','.'),invariant);
   string title=(fahrenheit?c*1.8+32:c).ToString("0.#")+(fahrenheit?" °F":" °C")+" • Cao Lãnh";
   return new Bulletin{title=title,body="Quan trắc tại Cao Lãnh, Đồng Tháp • "+when.ToString("HH:mm dd/MM/yyyy")+"|Nguồn: Trung tâm Dự báo KTTV quốc gia|"+title};
 }
 static string WeatherKey(){
   var saved=Data.Get("WeatherApiKeyProtected","");
   if(saved.Length>0)try{
     return Encoding.UTF8.GetString(System.Security.Cryptography.ProtectedData.Unprotect(Convert.FromBase64String(saved),null,System.Security.Cryptography.DataProtectionScope.CurrentUser));
   }catch(FormatException){}catch(System.Security.Cryptography.CryptographicException){}
   return Environment.GetEnvironmentVariable("WEATHERAPI_KEY")??"";
 }
 static void SaveWeatherKey(string value){
   if(value==WeatherKey())return;
   Data.C["WeatherApiKeyProtected"]=value.Length==0?"":Convert.ToBase64String(System.Security.Cryptography.ProtectedData.Protect(Encoding.UTF8.GetBytes(value),null,System.Security.Cryptography.DataProtectionScope.CurrentUser));
 }
 async void RefreshWeather(){
   string ma=Data.Get("MaDiaDanh","");if(ma=="")return;
   var p=(places??(places=ReadPlaces())).FirstOrDefault(x=>x.ma==ma);if(p==null)return;
   int request=++weatherRequest;bool fahrenheit=Data.Get("DonVi","°C")=="°F";string key=WeatherKey(),cache="TT"+p.ma+(fahrenheit?"F":"C");
   try{
     var pt=await Locate(p);if(request!=weatherRequest)return;
     var results=await Task.WhenAll(GetBulletin(false,pt,fahrenheit,key),GetBulletin(true,pt,fahrenheit,key));if(request!=weatherRequest)return;
     var best=results.FirstOrDefault(v=>v.title!=null);
     if(best==null&&(p.ma=="82"||p.ma_tinh=="82")){
       Bulletin station=null;try{station=await CaoLanh(fahrenheit);}catch(HttpRequestException){}catch(TaskCanceledException){}
       if(request!=weatherRequest)return;
       if(station!=null)best=station;
     }
     if(best!=null){string t=best.title.StartsWith(p.ToString())?best.title:p.ToString()+" • "+best.title;weather.Text=Data.C["BanTin"]=Data.C[cache+"Title"]=t;Data.C["DuBao"]=Data.C[cache+"Body"]=best.body;Data.C[cache+"Time"]=DateTime.Now.ToString("s");Data.Config();}
   }catch{}
 }
 void WeatherPanel(){
   ++weatherRequest;L("Tìm tỉnh, thành phố hoặc xã, phường");var input=T(Data.Get("DiaDiem",""));var list=new ListBox{Width=305,Height=90};right.Controls.Add(list);
   if(places==null)places=ReadPlaces();
   bool filling=false;Place chosen=places.FirstOrDefault(p=>p.ma==Data.Get("MaDiaDanh",""));
   Action filter=()=>{if(filling)return;chosen=null;list.Items.Clear();var words=Fold(input.Text).Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);list.Items.AddRange(places.Where(p=>words.All(p.SearchText.Contains)).Take(30).ToArray());};
   filter();chosen=places.FirstOrDefault(p=>p.ma==Data.Get("MaDiaDanh",""));input.TextChanged+=(s,e)=>{weatherRequest++;filter();};
   var unit=C(new[]{"°C","°F"},Data.Get("DonVi","°C"));L("Khóa WeatherAPI.com (tùy chọn)");var api=T(WeatherKey());api.UseSystemPasswordChar=true;
   var details=L(Data.Get("DuBao","").Replace("|",Environment.NewLine));
   Func<bool,Task> update=async force=>{
     var p=chosen;if(p==null){Note("Chọn địa danh trong danh sách.");return;}
     int request=++weatherRequest;bool fahrenheit=unit.Text=="°F";string key=api.Text.Trim(),u=unit.Text,cache="TT"+p.ma+(fahrenheit?"F":"C");
     Data.C["DiaDiem"]=p.ToString();Data.C["MaDiaDanh"]=p.ma;Data.C["DonVi"]=u;
     SaveWeatherKey(key);
     string old=Data.Get(cache+"Body","");DateTime stamp;
     string fallbackTitle=p.ToString();
     details.Text=old.Replace("|",Environment.NewLine);weather.Text=Data.Get(cache+"Title",fallbackTitle);Data.C["BanTin"]=weather.Text;Data.C["DuBao"]=old;Data.Config();
     if(!force&&DateTime.TryParseExact(Data.Get(cache+"Time",""),"s",invariant,DateTimeStyles.None,out stamp)&&DateTime.Now<stamp.AddMinutes(30))return;
     try{Note("Đang lấy thời tiết…");var pt=await Locate(p);if(request!=weatherRequest||details.IsDisposed)return;
       var results=await Task.WhenAll(GetBulletin(false,pt,fahrenheit,key),GetBulletin(true,pt,fahrenheit,key));if(request!=weatherRequest||details.IsDisposed)return;
       var best=results.FirstOrDefault(v=>v.title!=null);if(best==null && (p.ma=="82"||p.ma_tinh=="82")){
         Bulletin station=null;try{station=await CaoLanh(fahrenheit);}catch(HttpRequestException){}catch(TaskCanceledException){}
         if(request!=weatherRequest||details.IsDisposed)return;
         if(station!=null){weather.Text=Data.C["BanTin"]=Data.C[cache+"Title"]=station.title;Data.C["DuBao"]=Data.C[cache+"Body"]=station.body;details.Text=station.body.Replace("|",Environment.NewLine);Data.C[cache+"Time"]=DateTime.Now.ToString("s");Data.Config();Note("Bản tin trạm Cao Lãnh.");return;}
       }
       if(best==null){Note(old.Length>0?"Đang hiển thị bản lưu. Chưa kết nối được nguồn trực tuyến.":"Chưa cập nhật được thời tiết.");if(old=="")details.Text=results[0].body+"\r\n"+results[1].body;return;}
       var now=DateTime.Now;var sections=new List<string>{"Dự báo tại "+pt.name+" • "+now.ToString("HH:mm dd/MM")};
       for(int i=0;i<2;i++){var v=results[i];sections.Add((i==0?"Open-Meteo":"WeatherAPI.com")+" • "+v.title);sections.Add(v.body);}
       string body=string.Join("|",sections);string heading=best.title+" • "+pt.name;
       Data.C[cache+"Title"]=Data.C["BanTin"]=weather.Text=heading;Data.C[cache+"Body"]=Data.C["DuBao"]=body;Data.C[cache+"Time"]=now.ToString("s");details.Text=body.Replace("|",Environment.NewLine);Data.Config();Note("");
     }catch(Exception){if(!details.IsDisposed&&request==weatherRequest)Note("Chưa xác định được vị trí hoặc chưa kết nối được máy chủ.");}
   };
   Func<Task> choose=async()=>{var p=list.SelectedItem as Place;if(p==null)return;chosen=p;filling=true;input.Text=p.ToString();input.SelectionStart=input.Text.Length;filling=false;await update(false);};
   list.MouseClick+=async(s,e)=>{if(list.IndexFromPoint(e.Location)>=0)await choose();};
   list.KeyDown+=async(s,e)=>{if(e.KeyCode==Keys.Enter){e.Handled=true;await choose();}};
   unit.SelectedIndexChanged+=async(s,e)=>{if(chosen!=null)await update(false);};
   var refresh=B(right,"Cập nhật thời tiết",()=>{});refresh.Click+=async(s,e)=>await update(true);
 }
}
