using System;
using System.Drawing;
using System.Windows.Forms;

sealed class BindingNotice : Form {
 readonly Timer lifetime=new Timer{Interval=2800};
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {
    get{var p=base.CreateParams;p.ExStyle|=0x08000000|0x80|0x20|0x80000;return p;}
 }
 public BindingNotice(string status,string detail,Color accent){
    FormBorderStyle=FormBorderStyle.None;
    ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;
    BackColor=Color.FromArgb(19,28,38);Opacity=.97;
    var area=Screen.FromHandle(Game.GetForegroundWindow()).WorkingArea;
    int u=Math.Max(1,Math.Min(2,area.Width/1200));
    Bounds=new Rectangle(area.Left+(area.Width-430*u)/2,area.Top+25*u,430*u,78*u);
    Controls.Add(new Panel{BackColor=accent,Width=5*u,Dock=DockStyle.Left});
    Controls.Add(new Label{Text="同盟助手   /   "+status,ForeColor=accent,Font=new Font("Microsoft YaHei UI",17*u,FontStyle.Bold,GraphicsUnit.Pixel),Bounds=new Rectangle(20*u,10*u,400*u,27*u)});
    Controls.Add(new Label{Text=detail,ForeColor=Color.WhiteSmoke,AutoEllipsis=true,Font=new Font("Microsoft YaHei UI",14*u,GraphicsUnit.Pixel),Bounds=new Rectangle(20*u,42*u,400*u,28*u)});
    lifetime.Tick+=(a,b)=>Close();
    FormClosed+=(a,b)=>lifetime.Dispose();
    lifetime.Start();
 }
}
