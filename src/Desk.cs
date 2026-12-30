using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Web.Script.Serialization;

partial class Desk:Form {
 WebView2 web=new WebView2();
 TextBox url=new TextBox(),log=new TextBox();
 Label badge=new Label();
 System.Windows.Forms.Timer monitor=new System.Windows.Forms.Timer{Interval=200};
 BindingNotice notice;
 readonly GameOverlay overlay=new GameOverlay();
 readonly CheckBox floating=new Switch();
 string recentSource;
 bool videoFailed,waitingVideo;
 string windowTitle;
 Label state=new Label(),target=new Label();
 Button open=new ActionButton(),start=new ActionButton(),stop=new ActionButton();
 CheckBox auto=new Switch(),chat=new Switch(),video=new Switch();
 Game game;
 Reader reader=new Reader();
 CancellationTokenSource run;
 string previous, last;
 bool ready,hot,startHot,stopHot;
 public static readonly Regex Invite=new Regex(@"[\[【［]([a-zA-Z0-9]{14})[\]】］][^\r\n]{1,60}?邀请你加入卫戍协议\s*[:：]\s*规程\s*【[^】\r\n]{1,50}】");
 public static string Room(string s){
    var m=Regex.Match(s.Trim(),@"\A(?:https?://live\.bilibili\.com/(?:blanc/)?)?([1-9][0-9]{0,15})/?(?:[?#].*)?\z",RegexOptions.IgnoreCase);
    return m.Success?"https://live.bilibili.com/"+m.Groups[1]:null;
 }
 public static string Script(string name){
    using(var r=new StreamReader(typeof(Desk).Assembly.GetManifestResourceStream(name)))return r.ReadToEnd();
 }
 public static string Clean(string s){
    s=Regex.Replace(s,@"\s","").ToLowerInvariant();
    return Regex.IsMatch(s,@"\A[a-z0-9]{14}\z")?s:null;
 }
 public static async Task<string> Decode(Reader reader, Bitmap b,int pass){
    using(var line=KeyLine.Extract(b)){
       int scale=Math.Max(1,(int)Math.Round(85.0/line.Height));
       var key=Clean(await reader.Read(line,scale,pass%2==0?0:78));
       if(key==null)key=Clean(await reader.Read(line,scale,pass%2==0?78:0));
       return KeyLine.ResolveStems(line,key);
    }
 }
 static Color teal=Color.FromArgb(48,218,182);
 public Desk(){
    BuildInterface();
    BindingStatus("未绑定","切到加入同盟页，按 F8 绑定窗口",Color.FromArgb(255,202,102),false);
    monitor.Tick+=(sender,args)=>{RefreshBinding();RefreshOverlay();};
    monitor.Start();
    floating.CheckedChanged+=(a,b)=>RefreshOverlay();
    open.Enabled=start.Enabled=stop.Enabled=false;
    open.Click+=(a,b)=>{
       var addr=Room(url.Text);
       if(addr==null){Log("请输入 B 站直播间链接或数字房间号");return;}
       url.Text=addr;url.SelectionStart=0;idle.Hide();web.Show();web.CoreWebView2.Navigate(addr);
    };
    start.Click+=(a,b)=>BeginListening();
    stop.Click+=(a,b)=>Stop("已停止");
    Shown+=Init;
    FormClosed+=(a,b)=>{monitor.Dispose();overlay.Dispose();if(notice!=null)notice.Close();if(run!=null)run.Cancel();Game.UnregisterHotKey(Handle,7);Game.UnregisterHotKey(Handle,8);Game.UnregisterHotKey(Handle,9);};
 }
 void Log(string msg){log.AppendText(DateTime.Now.ToString("HH:mm:ss  ")+msg+Environment.NewLine);}
 async void Init(object sender,EventArgs args){
    startHot=Game.RegisterHotKey(Handle,7,0x4000,118);
    if(!startHot){
       start.Text="开始监听";
       Log("F7 已被占用，可点击开始监听。关闭冲突程序后重启助手可重试。");
    }
    bool bind=Game.RegisterHotKey(Handle,8,0x4000,119);
    stopHot=Game.RegisterHotKey(Handle,9,0x4000,120);
    hot=stopHot&&bind;
    if(!hot)BindingStatus("快捷键冲突",(!bind?"F8 ":"")+(!stopHot?"F9 ":"")+"被占用，请关闭旧版后重启",Color.LightSalmon,false);
    if(!hot)Log("F8 或 F9 已被占用，自动操作不可用。关闭冲突程序后重启");
    Log("助手已就绪。默认仅预览，开启自动加入后每轮只尝试一次。");
    try{
       await web.EnsureCoreWebView2Async();
       var core=web.CoreWebView2;
       await core.AddScriptToExecuteOnDocumentCreatedAsync(Script("clean.js"));
       core.Settings.AreDevToolsEnabled=false;
       core.NewWindowRequested+=(a,b)=>b.Handled=true;
       core.NavigationStarting+=(a,b)=>{ready=false;last=null;videoFailed=false;Stop("加载中");start.Enabled=false;
           Uri u;if(!Uri.TryCreate(b.Uri,UriKind.Absolute,out u)||u.Scheme!="https"||u.Host!="live.bilibili.com"){b.Cancel=true;state.Text="已拦截站外跳转";}};
       core.NavigationCompleted+=(a,b)=>{ready=b.IsSuccess;start.Enabled=ready&&run==null;state.Text=ready?"就绪 · 请确认已经播放":"打开失败 "+b.WebErrorStatus;};
       core.WebMessageReceived+=async(a,b)=>{
          if(run==null||!chat.Checked||!ready||b.Source!=core.Source)return;
          string s;try{s=b.TryGetWebMessageAsString();}catch{return;}
          var m=Invite.Match(s);
          if(m.Success)await Found(m.Groups[1].Value.ToLowerInvariant(),"弹幕",run);
       };
       open.Enabled=true;Log("直播画面自动隐藏滚动弹幕与礼物特效，右侧聊天区保留。");
    }catch(Exception e){Log(e.Message);}
 }
 void BindingStatus(string status,string detail,Color color,bool popup){
    badge.Text=status;badge.ForeColor=color;
    badge.BackColor=Color.FromArgb(color.R/5+12,color.G/5+17,color.B/5+22);
    target.Text=detail;
    if(!popup)return;
    Log(status+"  ·  "+detail);
    if(notice!=null&&!notice.IsDisposed)notice.Close();
    notice=new BindingNotice(status,detail,color);
    notice.Show();
 }
 void RefreshBinding(){
    if(game==null)return;
    if(!game.Alive){
       game=null;
       if(run!=null&&auto.Checked)Stop("绑定失效，已停止");
       BindingStatus("绑定失效","窗口已关闭，切到加入同盟页按 F8 重绑",Color.LightSalmon,true);
    }else if(game.Minimized)BindingStatus("已绑定",windowTitle+" 已最小化，请恢复窗口",Color.Gold,false);
    else if(!game.InputReady)BindingStatus("已绑定",windowTitle+" · 鼠标受限，请检查权限",Color.LightSalmon,false);
    else BindingStatus("已绑定",windowTitle+(game.Front?" · 游戏在前台":" · 等待切回游戏"),teal,false);
 }
 void RefreshOverlay(){
    if(!floating.Checked||game==null||!game.Front||game.Minimized||!game.Alive){
       overlay.Dismiss();
       return;
    }
    Rectangle rect;
    try{rect=game.Bounds();}catch{overlay.Dismiss();return;}
    bool listening=run!=null&&!run.IsCancellationRequested;
    string source=video.Checked&&!videoFailed?(chat.Checked?"弹幕 + 画面":"画面 OCR"):(chat.Checked?"弹幕":"未选来源");
    string message=state.Text;
    if(listening){
       message=acting?"正在输入邀请码":waitingVideo&&!videoFailed?(chat.Checked?"弹幕监听中 · 等待视频":"等待视频播放"):videoFailed?"仅监听弹幕 · 画面异常":"监听中";
    }
    string mode=(auto.Checked?"单次自动加入":"仅预览")+"   /   "+source;
    string shortcut=listening?(stopHot?"F9 停止":"F9 被占用"):run!=null?"正在停止":startHot?"F7 开始":"F7 被占用";
    string recent=last==null?"本轮暂无邀请码":"最近"+recentSource+"   "+last;
    overlay.Present(rect,game.InputReady?"已绑定":"已绑定 · 鼠标受限",message,mode,recent,shortcut,game.InputReady?teal:Color.LightSalmon);
 }
 void BindCurrent(){
    game=null;
    try{
       var g=new Game();
       windowTitle=g.Bind();
       game=g;
       BindingStatus("已绑定",windowTitle+(g.InputReady?" · 加入同盟页已确认":" · 鼠标受限，请检查权限"),g.InputReady?teal:Color.LightSalmon,true);
       if(!g.InputReady)Log("普通权限无法操作当前游戏。请让两者权限一致，重新绑定。");
    }catch(Exception e){BindingStatus("绑定失败",e.Message,Color.LightSalmon,true);}
 }
 protected override void WndProc(ref Message m){
    if(m.Msg==0x312){
       if((int)m.WParam==7&&startHot)BeginListening();
       else if((int)m.WParam==9&&stopHot)Stop("F9 已停止");
       else if((int)m.WParam==8&&hot){
          if(run==null)BindCurrent();
          else Log("正在监听，请先按 F9 停止再绑定");
       }
    }
    base.WndProc(ref m);
 }
 void Stop(string msg){if(run!=null)run.Cancel();state.Text=msg;}
 bool acting;
 async Task Found(string key,string src,CancellationTokenSource owner){
    if(owner!=run||owner.IsCancellationRequested||acting||last==key)return;
    recentSource=src;last=key;Log(src+"  ·  "+key);state.Text=src+"  "+key;
    if(!auto.Checked)return;
    acting=true;
    try{
      await game.Join(key,owner.Token);
      Stop("已点击加入，请在游戏内确认");
      Log("已发送粘贴和点击操作，监听结束。");
    }catch(OperationCanceledException){Stop("已取消");}
    catch(Exception e){Stop("操作中止");Log(e.Message);}
    finally{acting=false;}
 }
 async Task<Bitmap> Frame(string js){
    string json=await web.ExecuteScriptAsync(js);
    var ser=new JavaScriptSerializer();
    if(json=="null")return null;
    using(var ms=new MemoryStream()){
       if(json.StartsWith("[")){
          var pos=ser.Deserialize<double[]>(json);
          await web.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,ms);
          ms.Position=0;
          using(var img=new Bitmap(ms)){
             var rect=new Rectangle((int)Math.Round(pos[0]*img.Width),(int)Math.Round(pos[1]*img.Height),(int)Math.Round(pos[2]*img.Width),(int)Math.Round(pos[3]*img.Height));
             if(rect.Width<80||rect.Height<15||!new Rectangle(Point.Empty,img.Size).Contains(rect))return null;
             return img.Clone(rect,img.PixelFormat);
          }
       }
       var data=ser.Deserialize<string>(json);
       using(var stream=new MemoryStream(Convert.FromBase64String(data.Substring(data.IndexOf(',')+1))))
       using(var img=new Bitmap(stream))return new Bitmap(img);
    }
 }
 void StartBlocked(string reason){
    state.Text=reason;
    Log(reason);
 }
 async void BeginListening(){
    if(run!=null)return;
    if(!ready){StartBlocked("请先打开直播并等待加载完成");return;}
    await Listen();
 }
 async Task Listen(){
    if(run!=null||!ready)return;
    if(!video.Checked&&!chat.Checked){StartBlocked("请先选择识别来源");return;}
    if(auto.Checked&&(game==null||!hot)){StartBlocked("请先按 F8 绑定并确保 F9 可用");return;}
    if(auto.Checked&&(!game.Alive||game.Minimized||!game.InputReady)){
       RefreshBinding();StartBlocked(game==null?"绑定失效，请按 F8 重绑":game.Minimized?"请恢复游戏窗口":"鼠标受限，无法自动加入");return;
    }
    var owner=run=new CancellationTokenSource();
    auto.Enabled=chat.Enabled=video.Enabled=open.Enabled=start.Enabled=false;stop.Enabled=true;
    videoFailed=false;waitingVideo=video.Checked;previous=last=null;state.Text="监听中";Log(auto.Checked?"单次自动加入已开启，请将游戏保持在前台。":"预览模式，仅显示识别结果。");
    try{
       if(chat.Checked)await web.ExecuteScriptAsync(Script("watch.js"));
       bool readVideo=video.Checked;
       string js=Script("frame.js");
       for(int i=0;!owner.IsCancellationRequested;i++){
          if(readVideo&&!acting)try{
             using(var b=await Frame(js)){
                if(owner.IsCancellationRequested)break;
                waitingVideo=b==null;if(b==null){previous=null;if(last==null)state.Text="等待视频 · 请检查播放和可见区域";}
                else{
                   if(last==null)state.Text="监听中  ·  视频帧 "+b.Width+" × "+b.Height;
                   var key=await Decode(reader,b,i);
                   if(key!=null&&key==previous)await Found(key,"画面",owner);
                   previous=key;
                }
             }
          }
          catch(Exception err){
             if(!chat.Checked||owner.IsCancellationRequested)throw;
             videoFailed=true;readVideo=false;state.Text="仅监听弹幕";Log("画面识别暂停，弹幕继续。"+err.Message);
          }
          await Task.Delay(readVideo?200:400,owner.Token);
       }
    }catch(OperationCanceledException){}
    catch(Exception e){Stop("监听异常");Log(e.Message);}
    {
       owner.Cancel();
       while(acting)await Task.Delay(30);
       run=null;owner.Dispose();
       auto.Enabled=chat.Enabled=video.Enabled=open.Enabled=true;start.Enabled=ready;stop.Enabled=false;
    }
 }
 [STAThread] static void Main(){
    Game.SetProcessDpiAwarenessContext(new IntPtr(-4));
    Application.EnableVisualStyles();Application.Run(new Desk());
 }
}
