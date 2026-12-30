using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;

static class Theme {
 public static Color Mint=Color.FromArgb(83,226,193), Ink=Color.FromArgb(14,19,25), Panel=Color.FromArgb(23,31,40),Muted=Color.FromArgb(159,176,193);
 public static Font Face(float px,bool strong=false){return new Font("Microsoft YaHei UI",px,strong?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);}
 public static void Box(Graphics g,Color c,float x,float y,float w,float h,float r){
   using(var p=new GraphicsPath())using(var b=new SolidBrush(c)){
     float d=r*2;
     p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
     p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();
     g.FillPath(b,p);
   }
 }
 public static void Caption(Graphics g,string text,Font f,Color c,Rectangle rect,bool center){
    TextRenderer.DrawText(g,text,f,rect,c,TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|(center?TextFormatFlags.HorizontalCenter:0));
 }
}
sealed class ActionButton:Button{
 bool hover;
 public ActionButton(){DoubleBuffered=true;Cursor=Cursors.Hand;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;g.Clear(BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
    bool stop=Text.StartsWith("停止");
    Color bg=Enabled?(stop?Color.LightSalmon:Theme.Mint):Color.FromArgb(36,47,59);
    if(hover&&Enabled)bg=ControlPaint.Light(bg,.22f);
    Theme.Box(g,bg,0,0,Width-1,Height-1,Height*.19f);
    Theme.Caption(g,Text,Font,Enabled?Theme.Ink:Theme.Muted,ClientRectangle,true);
    if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-5,-5));
 }
}
sealed class Switch:CheckBox{
 public Switch(){DoubleBuffered=true;Cursor=Cursors.Hand;}
 protected override void OnCheckedChanged(EventArgs e){base.OnCheckedChanged(e);Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.Clear(BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
   float s=Height/36f,y=9*s;
   Theme.Box(g,Checked?(Enabled?Theme.Mint:Color.FromArgb(66,130,121)):Color.FromArgb(64,78,94),1,y,32*s,18*s,9*s);
   g.FillEllipse(Checked?Brushes.Black:Brushes.WhiteSmoke,1+(Checked?17:3)*s,y+3*s,12*s,12*s);
   int x=(int)(43*s);
   Theme.Caption(g,Text,Font,Enabled?ForeColor:Theme.Muted,new Rectangle(x,0,Width-x,Height),false);
   if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,ClientRectangle);
 }
}
sealed class Standby:Control{
 public Standby(){DoubleBuffered=true;BackColor=Theme.Ink;}
 protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
   float s=Font.Size/14f;
   int x=Width/2,y=Height/2-(int)(39*s);
   using(var p=new Pen(Color.FromArgb(22,31,40))){
     int step=(int)(36*s);
     for(int i=x%step;i<Width;i+=step)g.DrawLine(p,i,0,i,Height);
     for(int i=y%step;i<Height;i+=step)g.DrawLine(p,0,i,Width,i);
   }
   var saved=g.Save();
   g.TranslateTransform(x,y);g.ScaleTransform(s,s);
   using(var p=new Pen(Color.FromArgb(39,76,80),1)){
     for(int i=20;i<=60;i+=20)g.DrawEllipse(p,-i,-i,i*2,i*2);
     g.DrawLine(p,-72,0,72,0);g.DrawLine(p,0,-72,0,72);
     for(int i=0;i<60;i++){p.Color=Color.FromArgb(4+i,Theme.Mint);g.DrawLine(p,0,0,(float)Math.Cos((i-95)*Math.PI/180)*59,(float)Math.Sin((i-95)*Math.PI/180)*59);}
     p.Color=Theme.Mint;g.DrawLine(p,0,0,49,-34);
     using(var b=new SolidBrush(Theme.Mint)){g.FillEllipse(b,29,-27,7,7);g.FillEllipse(b,-4,-4,8,8);}
   }
   g.Restore(saved);
   using(var f=Theme.Face(21*s,true))Theme.Caption(g,"等待连接直播间",f,Color.White,new Rectangle(0,y+(int)(81*s),Width,(int)(34*s)),true);
   Theme.Caption(g,"在上方粘贴 B 站直播链接或房间号，按 Enter 打开",Font,Theme.Muted,new Rectangle(0,y+(int)(121*s),Width,(int)(26*s)),true);
 }
}
partial class Desk{
 [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr h,int key,ref int value,int size);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr w,string text);
 readonly Standby idle=new Standby();
 readonly Label brand=new Label(),history=new Label();
 float scale;
 int Px(float v){return (int)Math.Round(v*scale);}
 void Place(Control c,float x,float y,float w,float h){c.SetBounds(Px(x),Px(y),Px(w),Px(h));}
 void Arrange(){
    float w=ClientSize.Width/scale,h=ClientSize.Height/scale;
    Place(brand,66,16,105,40);Place(url,193,25,w-686,25);Place(open,w-468,16,109,40);
    Place(badge,w-337,20,86,32);Place(target,w-239,16,226,40);
    Place(chat,22,83,107,36);Place(video,132,83,136,36);Place(auto,279,83,170,36);Place(floating,460,83,148,36);
    Place(state,615,83,w-900,36);Place(start,w-268,82,134,38);Place(stop,w-122,82,102,38);
    Place(web,20,135,w-40,h-232);idle.Bounds=web.Bounds;
    Place(history,23,h-80,88,30);Place(log,120,h-75,w-141,62);
    Invalidate();
 }
 protected override void OnPaint(PaintEventArgs e){
    base.OnPaint(e);if(scale==0)return;
    var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(scale,scale);
    float w=ClientSize.Width/scale;
    using(var p=new Pen(Color.FromArgb(44,56,69)))g.DrawLine(p,20,71,w-20,71);
    Theme.Box(g,url.Focused?Theme.Mint:Color.FromArgb(53,68,81),178,16,w-659,40,8);
    Theme.Box(g,Theme.Ink,179,17,w-661,38,7);
    using(var p=new Pen(Theme.Mint,2.6f)){
       g.DrawPolygon(p,new Point[]{new Point(25,24),new Point(40,19),new Point(55,24),new Point(55,39),new Point(40,53),new Point(25,39)});
       g.DrawLine(p,33,34,47,34);g.DrawLine(p,40,27,40,41);
    }
 }
 void BuildInterface(){
    Text="卫戍协议  ·  同盟助手";AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;
    BackColor=Theme.Panel;ForeColor=Color.FromArgb(231,238,244);
    scale=1;
    using(var g=CreateGraphics())scale=Math.Max(.8f,Math.Min(g.DpiX/96f,Math.Min(Screen.PrimaryScreen.WorkingArea.Width/1230f,Screen.PrimaryScreen.WorkingArea.Height/855f)));
    int dark=1;DwmSetWindowAttribute(Handle,20,ref dark,4);
    Font=Theme.Face(14*scale);
    MinimumSize=new Size(Px(1110),Px(610));ClientSize=new Size(Px(1240),Px(810));CenterToScreen();
    brand.Text="同盟助手";brand.Font=Theme.Face(19*scale,true);history.Text="运行记录";history.ForeColor=Theme.Muted;
    foreach(var l in new[]{brand,history,badge,state,target}){l.TextAlign=ContentAlignment.MiddleLeft;l.AutoEllipsis=true;}
    target.ForeColor=Theme.Muted;target.Font=Theme.Face(13*scale);
    badge.TextAlign=ContentAlignment.MiddleCenter;badge.Font=Theme.Face(13*scale,true);
    state.ForeColor=teal;state.Text="等待打开直播";state.TextAlign=ContentAlignment.MiddleRight;
    open.Text="打开直播";start.Text="开始监听   F7";stop.Text="停止   F9";
    foreach(var btn in new[]{open,start,stop})btn.Font=Theme.Face(14*scale,true);
    chat.Text="新弹幕";video.Text="画面 OCR";auto.Text="自动加入（单次）";floating.Text="游戏悬浮窗";
    chat.Checked=video.Checked=floating.Checked=true;
    url.BackColor=Theme.Ink;url.ForeColor=ForeColor;url.BorderStyle=BorderStyle.None;
    url.GotFocus+=(a,b)=>Invalidate();url.LostFocus+=(a,b)=>Invalidate();
    url.KeyDown+=(a,b)=>{if(b.KeyCode==Keys.Enter){b.SuppressKeyPress=true;open.PerformClick();}};
    log.Multiline=true;log.ReadOnly=true;log.ScrollBars=ScrollBars.Vertical;log.BorderStyle=BorderStyle.None;
    log.BackColor=BackColor;log.ForeColor=Theme.Muted;log.Font=Theme.Face(13*scale);
    web.CreationProperties=new Microsoft.Web.WebView2.WinForms.CoreWebView2CreationProperties{UserDataFolder=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AllianceDesk","Web")};
    web.DefaultBackgroundColor=Theme.Ink;
    Controls.AddRange(new Control[]{url,open,brand,badge,target,chat,video,auto,floating,state,start,stop,idle,web,history,log});
    web.Hide();idle.BringToFront();SendMessage(url.Handle,0x1501,new IntPtr(1),"直播间链接或房间号");
    ClientSizeChanged+=(a,b)=>Arrange();Arrange();
 }
}



