using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

internal sealed class WordLabel : Label {
 public int MaxLines {get;set;}
 public bool FitContent {get;set;}
 const TextFormatFlags Flags=TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine;
 List<string> Lines(Graphics g,int width){
   var lines=new List<string>();
   foreach(var paragraph in Text.Replace("\r","").Split('\n')){
     string line="";
     foreach(var token in (MaxLines==2?paragraph.Replace("- Dân gian","-\u00a0Dân\u00a0gian"):paragraph).Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries)){
       string word=token.Replace('\u00a0',' ');
       string next=line.Length==0?word:line+" "+word;
       if(line.Length>0&&TextRenderer.MeasureText(g,next,Font,new Size(int.MaxValue,int.MaxValue),Flags).Width>width){
         lines.Add(line);line=word;
       }else line=next;
     }
     lines.Add(line);
   }
   return lines;
 }
 public string TooltipText(){using(var g=CreateGraphics())return string.Join(Environment.NewLine,Lines(g,360));}
 void Fit(){
   if(!FitContent||Width<=0||IsDisposed)return;
   using(var g=CreateGraphics())Height=Lines(g,ClientSize.Width).Count*LineHeight(g);
 }
 int LineHeight(Graphics g){return TextRenderer.MeasureText(g,"Ág",Font,new Size(int.MaxValue,int.MaxValue),Flags).Height;}
 protected override void OnTextChanged(EventArgs e){base.OnTextChanged(e);Fit();}
 protected override void OnFontChanged(EventArgs e){base.OnFontChanged(e);Fit();}
 protected override void OnResize(EventArgs e){base.OnResize(e);Fit();}
 protected override void OnPaint(PaintEventArgs e){
   int h=LineHeight(e.Graphics),y=0;
   var lines=Lines(e.Graphics,ClientSize.Width);
   int count=Math.Min(lines.Count,Height/h);
   if(MaxLines>0)count=Math.Min(count,MaxLines);
   for(int i=0;i<count;i++){
     string line=lines[i];
     if(MaxLines>0&&i==count-1&&lines.Count>count){
       while(line.Length>0&&TextRenderer.MeasureText(e.Graphics,line+"…",Font,new Size(int.MaxValue,int.MaxValue),Flags).Width>Width){
         int space=line.LastIndexOf(' ');line=space<0?"":line.Substring(0,space);
       }
       line+="…";
     }
     if(i==0&&line=="Sắp tới"){
       using(var iconFont=new Font("Segoe MDL2 Assets",Font.Size))TextRenderer.DrawText(e.Graphics,"\uE724",iconFont,new Rectangle(0,y,18,h),ForeColor,Flags);
       TextRenderer.DrawText(e.Graphics,line,Font,new Rectangle(20,y,Width-20,h),ForeColor,Flags);
     }else if(MaxLines==2&&line.EndsWith("- Dân gian",StringComparison.Ordinal)){
       string body=line.Substring(0,line.Length-10);
       TextRenderer.DrawText(e.Graphics,body,Font,new Rectangle(0,y,Width,h),ForeColor,Flags);
       int x=body.Length==0?0:TextRenderer.MeasureText(e.Graphics,body,Font,new Size(int.MaxValue,int.MaxValue),Flags).Width;
       using(var italic=new Font(Font,FontStyle.Italic))TextRenderer.DrawText(e.Graphics,"- Dân gian",italic,new Rectangle(x,y,Math.Max(1,Width-x),h),ForeColor,Flags);
     }else TextRenderer.DrawText(e.Graphics,line,Font,new Rectangle(0,y,Width,h),ForeColor,Flags);
     y+=h;
   }
 }
}

