using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
class Hover{
 static void Call(Control c,string name,EventArgs e){c.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(c,new object[]{e});}
 [STAThread] static void Main(){
 Application.EnableVisualStyles();
 if(Desk.Invite.Match("[demo0000000000]Test邀请你加入卫戍协议:规程【测试】").Groups[1].Value!="demo0000000000")throw new Exception("Invitation parser failed");
 int errors=0,count=0;
 foreach(float s in new[]{1f,1.5f,2f}){
 using(var f=new Form{BackColor=Theme.Panel,ForeColor=Color.White,Font=Theme.Face(14*s)})
 using(var strip=new Bitmap((int)(974*s),(int)(48*s)))
 using(var surface=Graphics.FromImage(strip)){
 surface.Clear(Theme.Panel);
 int index=0;int x=(int)(6*s);
 foreach(string label in new[]{"新弹幕","画面 OCR","自动加入（单次）","游戏悬浮窗","打开直播","开始监听   F7","停止   F9"}){
 bool isSwitch=label!="打开直播"&&!label.StartsWith("开始")&&!label.StartsWith("停止");
 Control c=isSwitch?(Control)new Switch():new ActionButton();
 f.Controls.Add(c);c.Text=label;c.Size=new Size((int)((new int[]{107,136,170,148,109,134,102})[index++]*s),(int)((isSwitch?36:38)*s));
 if(isSwitch)((Switch)c).Checked=!label.StartsWith("自动");
 for(int i=0;i<12;i++){
 c.Enabled=i%3!=0&&!(i==11&&label.StartsWith("停止"));
 if(isSwitch&&i%4==0&&i<8)((Switch)c).Checked=!((Switch)c).Checked;
 Call(c,i%2==0?"OnMouseEnter":"OnMouseLeave",EventArgs.Empty);
 using(var a=new Bitmap(c.Width,c.Height))using(var b=new Bitmap(c.Width,c.Height)){
 foreach(var t in new[]{a,b})using(var g=Graphics.FromImage(t)){
 g.Clear(t==a?Theme.Panel:Color.Magenta);
 Call(c,"OnPaint",new PaintEventArgs(g,c.ClientRectangle));
 }
 bool same=true;
 for(int y=0;y<a.Height&&same;y++)for(int j=0;j<a.Width;j++)if(a.GetPixel(j,y)!=b.GetPixel(j,y)){same=false;break;}
 if(!same)errors++;count++;
 if(i==11)surface.DrawImageUnscaled(b,x,(int)(6*s));
 }
 }
 x+=c.Width+(int)(8*s);
 }
 if(s==1.5f)strip.Save("hover150.png",System.Drawing.Imaging.ImageFormat.Png);
 }
 }
 Console.WriteLine("paint checks="+count+" failures="+errors);Environment.ExitCode=errors>0?1:0;
 }
}



