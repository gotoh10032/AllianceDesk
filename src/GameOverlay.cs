using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

sealed class GameOverlay : Form {
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr w,IntPtr order,int x,int y,int width,int height,uint flags);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr window);
 public bool Displayed {get{return IsHandleCreated&&IsWindowVisible(Handle);}}
 public void Dismiss(){
    if(Displayed)SetWindowPos(Handle,IntPtr.Zero,0,0,0,0,0x97);
 }
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {
    get{
       var p=base.CreateParams;
       // No activation, no taskbar entry, layered and mouse-transparent.
       p.ExStyle|=0x08000000|0x80|0x20|0x80000;
       return p;
    }
 }
 string binding="",status="",mode="",recent="",keyHint="";
 Color accent;
 public GameOverlay(){
    FormBorderStyle=FormBorderStyle.None;
    StartPosition=FormStartPosition.Manual;
    ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;
    BackColor=Color.FromArgb(15,23,32);Opacity=.94;
    AutoScaleMode=AutoScaleMode.None;
 }
 public void Present(Rectangle client,string bound,string message,string options,string code,string shortcut,Color color){
    float scale=Math.Max(.85f,Math.Min(1.8f,client.Width/1600f));
    var rect=new Rectangle(client.X+(int)(16*scale),client.Y+client.Height/9,(int)(306*scale),(int)(117*scale));
    if(Bounds!=rect)Bounds=rect;
    if(binding!=bound||status!=message||mode!=options||recent!=code||keyHint!=shortcut||accent!=color){
       binding=bound;status=message;mode=options;recent=code;keyHint=shortcut;accent=color;
       Invalidate();
    }
    if(!Displayed){
       CreateControl();
       SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,0x53);
    }
 }
 void Line(Graphics g,string text,int x,int y,int w,int size,Color color,bool bold,bool right){
    float s=ClientSize.Width/306f;
    using(var f=new Font("Microsoft YaHei UI",size*s,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
    TextRenderer.DrawText(g,text,f,new Rectangle((int)(x*s),(int)(y*s),(int)(w*s),(int)(24*s)),color,
        TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding|(right?TextFormatFlags.Right:TextFormatFlags.Left));
 }
 protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;
    float s=ClientSize.Width/306f;
    g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
    using(var b=new SolidBrush(accent))g.FillEllipse(b,15*s,15*s,7*s,7*s);
    using(var pen=new Pen(Color.FromArgb(51,65,78),s))g.DrawLine(pen,15*s,37*s,291*s,37*s);
    Color key=keyHint.Contains("占用")||keyHint.Contains("F9")?Color.LightSalmon:Theme.Mint;
    Theme.Box(g,Color.FromArgb(key.R/6+10,key.G/6+18,key.B/6+23),211*s,69*s,80*s,30*s,6*s);
    Line(g,"同盟助手",30,6,85,14,Color.White,true,false);
    Line(g,binding,106,6,185,13,accent,false,true);
    Line(g,status,15,41,276,16,Color.White,true,false);
    Line(g,mode,15,65,190,13,Theme.Muted,false,false);
    Line(g,recent,15,87,194,13,Color.FromArgb(177,211,221),false,false);
    using(var f=Theme.Face(13*s,true))Theme.Caption(g,keyHint,f,key,new Rectangle((int)(211*s),(int)(69*s),(int)(80*s),(int)(30*s)),true);
 }
}
