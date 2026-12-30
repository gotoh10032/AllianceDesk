using System;
using System.Drawing;
using System.Collections.Generic;

// The key is right aligned. Its left edge moves with the widths of all 14 glyphs.
static class KeyLine {
    static int[] Peaks(Bitmap image){
        var peak=new int[image.Width];
        for(int x=0;x<image.Width;x++)
            for(int y=0;y<image.Height;y++)
                peak[x]=Math.Max(peak[x],image.GetPixel(x,y).G);
        return peak;
    }

    public static Bitmap Extract(Bitmap band){
        var peak=Peaks(band);
        // Find the space between the label and the first glyph.
        int best=0,gap=0,left=(int)Math.Round(band.Width*.30);
        for(int x=0;x<band.Width*.49;x++){
            if(peak[x]<86){gap++;continue;}
            if(x>band.Width*.095 && gap>best){
                best=gap;
                left=x-Math.Min(gap/2,Math.Max(1,band.Height/5));
            }
            gap=0;
        }
        return band.Clone(new Rectangle(left,0,band.Width-left,band.Height),band.PixelFormat);
    }

    public static string ResolveStems(Bitmap line,string key){
        if(key==null||key.IndexOfAny(new[]{'1','i','l'})<0)return key;
        var peak=Peaks(line);
        var chars=key.ToCharArray();
        int best=0;
        List<Point> spans=null;
        foreach(int level in new[]{85,95,100,105,90,80,75,70,110}){
            var candidate=new List<Point>();
            for(int x=0;x<peak.Length;){
                if(peak[x]<level){x++;continue;}
                int start=x;
                while(x<peak.Length&&peak[x]>=level)x++;
                candidate.Add(new Point(start,x));
            }
            if(candidate.Count>key.Length||candidate.Count<key.Length-2)continue;
            if(spans==null||candidate.Count>spans.Count){spans=candidate;best=level;}
            if(candidate.Count==key.Length)break;
        }
        if(spans==null)return key;
        for(int i=0;i<chars.Length;i++){
            if(chars[i]!='1'&&chars[i]!='i'&&chars[i]!='l')continue;
            // Touching letters can merge into a single span. Align from the closer end.
            if(spans.Count<key.Length&&i>=4&&i<key.Length-4)continue;
            var span=spans[i<key.Length/2?i:spans.Count-key.Length+i];
            int width=span.Y-span.X;
            if(width>line.Height*.27)continue;
            int longest=0,stem=0;
            for(int x=span.X;x<span.Y;x++){
                int count=0;
                for(int y=0;y<line.Height;y++){
                    count=line.GetPixel(x,y).G>=best?count+1:0;
                    if(count>longest){longest=count;stem=x;}
                }
            }
            if(longest<line.Height*.415)continue;
            // A downscaled flag may be dimmer than the main vertical stroke.
            int edge=span.X;
            while(edge>0&&peak[edge-1]>=62&&stem-edge<line.Height*.22)edge--;
            if(stem-edge>=line.Height*.08 && span.Y-edge>line.Height*.135){
                bool flag=false,foot=false;
                for(int y=0;y<line.Height;y++){
                    if(line.GetPixel(edge,y).G<62)continue;
                    if(y<line.Height*.48)flag=true;else foot=true;
                }
                if(flag&&!foot){chars[i]='1';continue;}
            }
            if(width<=line.Height*.135)chars[i]='l';
            else if(stem-span.X>=line.Height*.075){
                int upper=0,lower=0;
                for(int y=0;y<line.Height;y++){
                    if(line.GetPixel(span.X,y).G<best)continue;
                    if(y<line.Height*.48)upper++;else lower++;
                }
                if(upper>0&&lower==0)chars[i]='1';
            }
        }
        return new string(chars);
    }
}
