using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Media.Ocr;
using Windows.Graphics.Imaging;
using Windows.Globalization;
using System.Threading.Tasks;

class Reader {
    OcrEngine engine=OcrEngine.TryCreateFromLanguage(new Language("en-US"));
    public async Task<string> Read(Bitmap src,int scale,int t){
        int w=src.Width*scale,h=src.Height*scale;
        using(var b=new Bitmap(w+40,h+40)){
            using(var g=Graphics.FromImage(b)){
                g.Clear(Color.Black);
                g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(src,20,20,w,h);
            }
            var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
            byte[] bytes=new byte[d.Stride*d.Height];
            System.Runtime.InteropServices.Marshal.Copy(d.Scan0,bytes,0,bytes.Length);
            b.UnlockBits(d);
            for(int i=0;i<bytes.Length;i+=4){
                int v=bytes[i+1];
                bytes[i]=bytes[i+1]=bytes[i+2]=(byte)(t==0?255-v:v>=t?0:255);
            }
            using(var sb=SoftwareBitmap.CreateCopyFromBuffer(bytes.AsBuffer(),BitmapPixelFormat.Bgra8,b.Width,b.Height,BitmapAlphaMode.Ignore)){
                if(engine==null)throw new Exception("请安装 Windows 英语 OCR");
                return (await engine.RecognizeAsync(sb)).Text;
            }
        }
    }
}
