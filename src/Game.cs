using System;
using System.Drawing;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

class Game {
 [DllImport("user32.dll")] public static extern bool SetProcessDpiAwarenessContext(IntPtr value);
 [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint vk);
 [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr h,int id);
 [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint pid);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,StringBuilder b,int n);
 [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out RECT r);
 [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref Point p);
 [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
 [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h,uint flags);
 [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);
 [DllImport("user32.dll")] static extern void mouse_event(int flags,int x,int y,int data,UIntPtr extra);
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
 struct RECT{public int x,y,w,h;}
 IntPtr hwnd;
 uint process;
 [DllImport("user32.dll")] static extern bool GetCursorPos(out Point p);
 public bool InputReady {get;private set;}
 public bool Alive {get{uint p;return GetWindowThreadProcessId(hwnd,out p)!=0 && p==process;}}
 public bool Minimized {get{return IsIconic(hwnd);}}
 public bool Front {get{return GetForegroundWindow()==hwnd;}}
 public string Bind(){
    hwnd=GetForegroundWindow();
    GetWindowThreadProcessId(hwnd,out process);
    if(process==0 || process==System.Diagnostics.Process.GetCurrentProcess().Id)throw new Exception("请切到游戏再按 F8");
    var s=new StringBuilder(256);
    GetWindowText(hwnd,s,256);
    Check(true);
    Point cursor;
    InputReady=GetCursorPos(out cursor)&&SetCursorPos(cursor.X,cursor.Y);
    return s.Length==0?"游戏窗口":s.ToString();
 }
 public static Point At(Size s,double x,double y){return new Point((int)(s.Width*x),(int)(s.Height*y));}
 public static bool Matches(Bitmap b,bool field){
    Func<double,double,Color> sample=(x,y)=>{var p=At(b.Size,x,y);return b.GetPixel(p.X,p.Y);};
    int orange=0,green=0,gray=0;
    for(int i=0;i<18;i++){
      var a=sample(.736+i*.006,.86);
      var c=sample(.736+i*.006,.46);
      var d=sample(.70+i*.009,.774);
      if(a.R>145 && a.G>62 && a.G<210 && a.B<100 && a.R>a.G+30)orange++;
      if(c.G>110 && c.R<92 && c.B>75 && c.G>c.R+60)green++;
      if(d.G>=25 && d.G<105 && Math.Abs(d.R-d.B)<17)gray++;
    }
    return orange>=10 && green>=10 && (!field || gray>=5);
 }
 internal Rectangle Bounds(){
    uint p;RECT r;Point pt=Point.Empty;
    if(GetWindowThreadProcessId(hwnd,out p)==0 || p!=process || IsIconic(hwnd) ||
       !GetClientRect(hwnd,out r)||!ClientToScreen(hwnd,ref pt)||r.w<640||r.h<360)
       throw new Exception("游戏窗口不可用或已最小化");
    return new Rectangle(pt,new Size(r.w,r.h));
 }
 Rectangle Check(bool field){
    Rectangle r=Bounds();
    if(GetForegroundWindow()!=hwnd)throw new Exception("请让游戏保持前台");
    using(var b=new Bitmap(r.Width,r.Height)){
       using(var g=Graphics.FromImage(b))g.CopyFromScreen(r.Location,Point.Empty,r.Size);
       if(!Matches(b,field))throw new Exception("请切到加入同盟页，保持 16:9 且无遮挡");
    }
    return r;
 }
 void Guard(Rectangle r,CancellationToken token){
    token.ThrowIfCancellationRequested();
    if(GetForegroundWindow()!=hwnd||Bounds()!=r)throw new Exception("焦点或窗口位置变化，已中止");
    foreach(int k in new[]{16,17,18,91,92,120})if(GetAsyncKeyState(k)<0)throw new OperationCanceledException();
 }
 async Task Click(Rectangle r,double y,CancellationToken token){
    var p=At(r.Size,.778,y);p.Offset(r.Location);
    Guard(r,token);
    if(!SetCursorPos(p.X,p.Y))throw new Exception("已绑定，但无法移动鼠标。请检查游戏和助手的权限是否一致");
    await Task.Delay(35,token);
    Guard(r,token);
    if(Cursor.Position!=p || GetAncestor(WindowFromPoint(p),2)!=hwnd)throw new Exception("鼠标移动或游戏被遮挡");
    mouse_event(2,0,0,0,UIntPtr.Zero);
    try{await Task.Delay(28);}finally{mouse_event(4,0,0,0,UIntPtr.Zero);}
 }
 internal async Task<Rectangle> Fill(string code,CancellationToken token){
    token.ThrowIfCancellationRequested();
    Bounds();
    if(GetForegroundWindow()!=hwnd){SetForegroundWindow(hwnd);await Task.Delay(180,token);}
    var r=Check(true);
    await Click(r,.772,token);
    await Task.Delay(135,token);
    Guard(r,token);
    Clipboard.SetText(code);
    SendKeys.SendWait("^a");
    Guard(r,token);
    SendKeys.SendWait("^v");
    await Task.Delay(200,token);
    Guard(r,token);
    return r;
 }
 public async Task Join(string code,CancellationToken token){
    var r=await Fill(code,token);
    Guard(r,token);
    if(Check(false)!=r)throw new Exception("游戏位置改变");
    await Click(r,.86,token);
 }
}



