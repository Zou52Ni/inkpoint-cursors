using System;
using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Inkpoint {
    static readonly Brush K=Brushes.Black, W=Brushes.White;
    static readonly int[] scales={32,40,48,56,64,72,80,96,112,128};
    static readonly string[] roles="Arrow Help AppStarting Wait Crosshair IBeam NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Hand Pin Person".Split(' ');
    static readonly string[] extras="ColResize RowResize ZoomIn ZoomOut Grab Grabbing Cell VerticalText Copy Alias ContextMenu".Split(' ');
    const int frames=24;
    static DrawingContext dc;
    static Pen Round(Brush b,double w) {
        return new Pen(b,w) { StartLineCap=PenLineCap.Round, EndLineCap=PenLineCap.Round, LineJoin=PenLineJoin.Round };
    }
    static void Solid(string s,double border=.97) {
        var g=Geometry.Parse(s);
        dc.DrawGeometry(W,Round(W,border*2),g);
        dc.DrawGeometry(K,null,g);
    }
    static void Stroke(string s,double w,double border=.93) {
        var g=Geometry.Parse(s);
        dc.DrawGeometry(null,Round(W,w+2*border),g);
        dc.DrawGeometry(null,Round(K,w),g);
    }
    static void Dot(double x,double y,double r, double border=1.05) {
        dc.DrawEllipse(W,null,new Point(x,y),r+border,r+border);
        dc.DrawEllipse(K,null,new Point(x,y),r,r);
    }
    static void Spinner(bool small,int frame) {
        double x=small?23.55:16, y=small?22.05:16;
        dc.PushTransform(new RotateTransform(frame*360.0/frames,x,y));
        if (small) {
            Stroke("M26.881 19.265 A4.34 4.34 0 1 1 21.131 18.447",1.9,.86);
        } else {
            Stroke("M22.473 11.801 A7.72 7.72 0 1 1 11.462 9.754",2.62,.96);
            Dot(17.41,8.45,1.16,.88);
        }
        dc.Pop();
    }
    static void PointingHand(string role) {
        if (role!="Hand") dc.PushTransform(new TranslateTransform(-2.1,.48));
        Solid("M10.72 17.57 V8.72 C10.72 6.62 13.70 6.62 13.70 8.72 " +
            "V11.49 Q13.70 11.94 14.16 12.01 L17.83 12.66 " +
            "C20.13 13.04 21.17 14.43 21.17 16.48 V18.66 " +
            "C21.17 22.07 18.84 24.39 15.54 24.39 " +
            "C13.55 24.39 12.22 23.66 10.81 22.21 L7.64 18.92 " +
            "C6.09 17.24 8.14 15.15 9.82 16.64 L10.72 17.57 Z",1.01);
        if (role!="Hand") dc.Pop();
        if (role=="Pin") {
            Solid("M22.02 17.46 C20.99 16.46 17.98 13.82 17.98 11.78 " +
                  "C17.98 9.27 19.88 7.47 22.34 7.47 C24.80 7.47 26.70 9.27 26.70 11.78 " +
                  "C26.70 13.82 23.69 16.46 22.66 17.46 Q22.34 17.78 22.02 17.46 Z",1.04);
            dc.DrawEllipse(W,null,new Point(22.34,11.78),1.36,1.36);
        } else if (role=="Person") {
            Dot(22.34,10.18,2.67,1.01);
            Solid("M18.06 15.37 Q18.06 14.14 19.44 14.14 H25.24 Q26.62 14.14 26.62 15.37 " +
                  "C26.62 19.06 18.06 19.06 18.06 15.37 Z",1.02);
        }
    }
    static void Draw(string role,int frame) {
        if (HasDart(role)) {
            Solid("M5.46 7.52 C5.02 6.08 6.08 5.02 7.52 5.46 L20.64 10.13 " +
                  "C22.56 10.83 22.62 12.37 20.76 13.2 L16.62 15.03 Q15.52 15.52 15.03 16.62 " +
                  "L13.2 20.76 C12.37 22.62 10.83 22.56 10.13 20.64 Z",1.08);
        }
        switch(role) {
        case "Help":
            Stroke("M20.55 19.7 C20.72 15.43 28.44 15.32 28.06 19.87 C27.84 22.37 24.25 22.16 24.25 24.38",1.88,.88);
            Dot(24.25,27.89,1.08,.87);
            break;
        case "AppStarting": case "Wait":
            Spinner(role=="AppStarting",frame); break;
        case "Crosshair":
            Stroke("M16 9.8 A6.2 6.2 0 1 1 15.99 9.8 Z M16 4.5 V10.65 M16 21.35 V27.5 M4.5 16 H10.65 M21.35 16 H27.5",1.49,.84);
            Dot(16,16,.92,.65); break;
        case "IBeam":
            Stroke("M16 7 L16 25 M11.95 5.95 Q14.64 5.95 16 7.53 Q17.36 5.95 20.05 5.95 M11.95 26.05 Q14.64 26.05 16 24.47 Q17.36 26.05 20.05 26.05",1.40,.84);
            break;
        case "NWPen":
            Solid("M4.87 26.51 L6.5 22.1 Q6.63 21.75 6.95 21.4 L23.41 4.94 Q24.33 4.02 25.25 4.94 L26.98 6.67 Q27.9 7.59 26.98 8.51 L10.52 24.97 Q10.17 25.29 9.82 25.42 L5.41 27.05 Q4.52 27.4 4.87 26.51 Z");
            dc.DrawGeometry(null,Round(W,.98),Geometry.Parse("M20.86 7.05 L24.88 11.07 M6.65 21.3 L10.61 25.26")); break;
        case "No":
            Stroke("M16 6.9 A9.1 9.1 0 1 1 15.99 6.9 Z M9.55 9.55 L22.45 22.45",2.36,.97); break;
        case "SizeNS": case "SizeWE": case "SizeNWSE": case "SizeNESW":
            double angle=role=="SizeNS"?0:role=="SizeWE"?90:role=="SizeNWSE"?-45:45;
            dc.PushTransform(new RotateTransform(angle,16,16));
            Solid("M15.19 4.69 Q16 3.46 16.81 4.69 L20.19 9.77 Q20.96 11.02 19.57 11.02 H17.05 V20.98 H19.57 Q20.96 20.98 20.19 22.23 L16.81 27.31 Q16 28.54 15.19 27.31 L11.81 22.23 Q11.04 20.98 12.43 20.98 H14.95 V11.02 H12.43 Q11.04 11.02 11.81 9.77 Z");
            dc.Pop(); break;
        case "SizeAll":
            string arm="M15 16 V9.27 H13.04 Q11.92 9.27 12.57 8.26 L15.33 4.11 Q16 3.09 16.67 4.11 L19.43 8.26 Q20.08 9.27 18.96 9.27 H17 V16 Z";
            for(int pass=0;pass<2;pass++) for(int i=0;i<4;i++) {
                dc.PushTransform(new RotateTransform(i*90,16,16));
                dc.DrawGeometry(pass==0?W:K,pass==0?Round(W,1.83):null,Geometry.Parse(arm));
                dc.Pop();
            }
            dc.DrawRectangle(K,null,new Rect(15,15,2,2));
            break;
        case "UpArrow":
            Solid("M15.06 5.11 Q16 3.72 16.94 5.11 L22.1 13.65 C22.7 14.61 22.06 15.45 21.1 15.17 L17.45 14.22 V25.88 Q17.45 27.15 16.15 27.15 H15.85 Q14.55 27.15 14.55 25.88 V14.22 L10.9 15.17 C9.94 15.45 9.3 14.61 9.9 13.65 Z"); break;
        case "Hand": case "Pin": case "Person": PointingHand(role); break;
        default: if (role!="Arrow") DrawExtra(role); break;
        }
    }

    // Chromium has its own cursors for these CSS values. Keep their hot spots in CSS pixels.
    static void DrawExtra(string role) {
        switch (role) {
        case "ColResize": case "RowResize":
            dc.PushTransform(new RotateTransform(role=="RowResize"?90:0,16,16));
            Stroke("M16 6 V26",2,.96);
            Stroke("M4.35 16 H11.45 M7.98 12.28 L4.28 16 L7.98 19.72 M20.55 16 H27.65 M24.02 12.28 L27.72 16 L24.02 19.72",2,.95);
            dc.Pop(); break;
        case "ZoomIn": case "ZoomOut":
            Stroke("M13 5.04 A7.96 7.96 0 1 1 12.99 5.04 Z M18.68 18.68 L26.75 26.75",2.16,.98);
            Stroke(role=="ZoomIn"?"M9.97 13 H16.03 M13 9.97 V16.03":"M9.97 13 H16.03",1.92,.87);
            break;
        case "Grab":
            Solid("M10.04 17.02 L7.78 9.21 C7.18 6.95 10.15 6.09 10.93 8.1 L13.46 14.48 " +
                  "L12.56 6.76 C12.36 4.22 15.81 3.94 16.03 6.46 L16.87 14.24 " +
                  "L17.79 7.55 C18.13 5.28 21.25 5.62 21.11 7.97 L20.5 15.51 " +
                  "L22.67 11.08 C23.64 9.19 26.22 10.14 25.55 12.28 L23.17 21.13 " +
                  "C22.19 24.95 20.32 27.11 16.12 27.11 C12.98 27.11 11.39 25.45 9.97 23.61 " +
                  "L5.35 17.09 C4.12 15.26 6.31 13.69 7.79 15.01 Z");
            break;
        case "Grabbing":
            Solid("M8.53 15.51 V12.14 C8.53 9.54 11.81 8.92 12.61 10.62 C13.15 8.34 16.7 8.21 17.1 10.52 " +
                  "C18.26 8.99 20.93 9.73 21.06 11.73 C22.41 10.58 24.57 11.72 24.57 13.6 V17.56 " +
                  "C24.57 22.29 21.87 25.07 16.79 25.07 C13.15 25.07 11.14 23.94 9.04 21.48 " +
                  "L6.32 18.24 Q4.39 15.4 8.53 15.51 Z");
            dc.DrawGeometry(null,Round(W,1.02),Geometry.Parse("M12.56 9.98 V13.78 M17.14 9.96 V13.81 M21.14 11.04 V14.31 M7.33 15.43 H11.5 Q14.29 15.43 13.46 18.23 L12.92 19.44"));
            break;
        case "Cell":
            Solid("M13.6 5.4 H18.4 V13.6 H26.6 V18.4 H18.4 V26.6 H13.6 V18.4 H5.4 V13.6 H13.6 Z");
            dc.DrawGeometry(W,null,Geometry.Parse("M15.14 7 H16.86 V15.14 H25 V16.86 H16.86 V25 H15.14 V16.86 H7 V15.14 H15.14 Z"));
            break;
        case "VerticalText":
            dc.PushTransform(new RotateTransform(90,16,16));
            Draw("IBeam",0);
            dc.Pop(); break;
        case "Copy":
            Dot(23.55,22.41,5.9,1);
            dc.DrawGeometry(null,Round(W,1.84),Geometry.Parse("M20.67 22.41 H26.43 M23.55 19.53 V25.29"));
            break;
        case "Alias":
            Stroke("M18.26 26.31 Q18.26 20.15 24.63 20.15 H27.65 M24.28 16.86 L27.65 20.15 L24.28 23.44",2.2,1.02);
            break;
        case "ContextMenu":
            dc.DrawRoundedRectangle(K,Round(W,1.95),new Rect(16.6,16.35,13.4,12),2.34,2.34);
            dc.DrawGeometry(null,Round(W,1.23),Geometry.Parse("M19.92 19.53 H26.68 M19.92 22.35 H26.68 M19.92 25.17 H24.38"));
            break;
        default: throw new ArgumentException(role);
        }
    }

    static bool HasDart(string role) {
        switch (role) {
            case "Arrow": case "Help": case "AppStarting": case "Copy": case "Alias": case "ContextMenu": return true;
            default: return false;
        }
    }

    static int Hotspot(string role, int i, bool vertical) {
        double v=16;
        if (HasDart(role)) v=5.6;
        if (role=="Hand") v=vertical?7.26:12.21;
        if (role=="Pin" || role=="Person") v=vertical?7.74:10.11;
        if (role=="UpArrow" && vertical) v=4.52;
        if (role=="NWPen") v=vertical?27.18:4.78;
        if (role=="ZoomIn" || role=="ZoomOut") v=13;
        return (int)Math.Floor(v*scales[i]/32);
    }

    // Draw each size independently at 3x, then box-filter premultiplied channels.
    static byte[] Pixels(string role, int frame,int i) {
        int n=scales[i], N=3*n;
        var v=new DrawingVisual();
        using(dc=v.RenderOpen()) {
            dc.PushTransform(new ScaleTransform(N/32.0,N/32.0));
            Draw(role,frame);
            dc.Pop();
        }
        var bmp=new RenderTargetBitmap(N,N,96,96,PixelFormats.Pbgra32);
        bmp.Render(v);
        byte[] raw=new byte[N*N*4];
        bmp.CopyPixels(raw,N*4,0);
        double[] ink=new double[n*n],alpha=new double[n*n],tmp=new double[n*n],shadow=new double[n*n];
        for(int y=0;y<N;y++)for(int x=0;x<N;x++){
            int q=y/3*n+x/3;
            ink[q]+=raw[(y*N+x)*4]/9.0;
            alpha[q]+=raw[(y*N+x)*4+3]/9.0;
        }
        bool hand=role=="Hand" || role=="Pin" || role=="Person";
        bool extra=Array.IndexOf(extras,role)>=0;
        double scale=n/32.0, sigma=scale*(hand?1.04:extra ? .65:1.32);
        int radius=(int)Math.Ceiling(sigma*3);
        double[] kernel=new double[radius+1];
        for(int k=0;k<=radius;k++) kernel[k]=Math.Exp(-k*k/(2*sigma*sigma))/(sigma*2.50663);
        for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            for(int k=Math.Max(-x,-radius);k<=Math.Min(n-1-x,radius);k++) tmp[y*n+x]+=alpha[y*n+x+k]*kernel[Math.Abs(k)];
        for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            for(int k=Math.Max(-y,-radius);k<=Math.Min(n-1-y,radius);k++) shadow[y*n+x]+=tmp[(y+k)*n+x]*kernel[Math.Abs(k)];
        int stride=((n+31)/32)*4;
        byte[] data=new byte[4*n*n+stride*n];
        int dy=(int)Math.Round(scale*(hand ? .78 : extra ? .62 : 1.03));

        for(int y=0;y<n;y++)for(int x=0;x<n;x++) {
            int j=y*n+x,p=4*((n-1-y)*n+x);
            double a=alpha[j], c=ink[j];
            if(y>=dy) a+=shadow[j-dy*n]*(hand ? .22 : extra ? .145 : .235)*(1-a/255);

            data[p+3]=(byte)Math.Round(Math.Min(255,a));
            if(data[p+3]==0)data[4*n*n+(n-1-y)*stride+x/8]|=(byte)(128>>(x%8));
            else data[p]=data[p+1]=data[p+2]=(byte)Math.Round(Math.Min(255,c*255/a));
        }
        return data;
    }
    static byte[] Cur(string role,int frame) {

        // Windows' animated cursor loader accepts fewer embedded sizes per frame.
        int[] ids=role=="AppStarting"||role=="Wait"?new int[]{0,1,2,4,6,7}:new int[]{0,1,2,3,4,5,6,7,8,9};
        using(var ms = new MemoryStream())using(var b=new BinaryWriter(ms)) {
            b.Write((short)0); b.Write((short)2); b.Write((short)ids.Length);
            int pos=6+ids.Length*16;
            foreach(int i in ids) {
                int n=scales[i],size=40+n*(n*4+((n+31)/32)*4);
                b.Write((byte)n); b.Write((byte)n); b.Write((short)0);
                b.Write((ushort)Hotspot(role,i,false)); b.Write((ushort)Hotspot(role,i,true));
                b.Write(size); b.Write(pos); pos+=size;
            }
            foreach(int i in ids) {
                int n=scales[i];
                b.Write(40); b.Write(n); b.Write(2*n); b.Write((short)1); b.Write((short)32);
                b.Write(0); b.Write(4*n*n); b.Write(new byte[16]);
                b.Write(Pixels(role,frame,i));
            }
            return ms.ToArray();
        }
    }
    // ACON, 24 frames with two 1/60-second ticks per frame. All CUR chunks are even length.
    static byte[] Ani(string role) {
        using(var ms = new MemoryStream())using(var b=new BinaryWriter(ms)) {
            byte[] first=Cur(role,0);
            int length=4+frames*(first.Length+8);
            b.Write("RIFF".ToCharArray()); b.Write(4+44+8+length); b.Write("ACONanih".ToCharArray());
            foreach(int j in new int[]{36,36,frames,frames,0,0,0,0,2,1}) b.Write(j);
            b.Write("LIST".ToCharArray()); b.Write(length); b.Write("fram".ToCharArray());
            for(int f=0;f<frames;f++) {
                byte[] cur=f==0?first:Cur(role,f);
                b.Write("icon".ToCharArray()); b.Write(cur.Length); b.Write(cur);
            }
            return ms.ToArray();
        }
    }
    [STAThread] static void Main() {
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        foreach(string folder in new[]{"cursors","extras","extension","docs"}) Directory.CreateDirectory(folder);
        foreach(string role in roles) {
            bool ani=role=="AppStarting"||role=="Wait";
            File.WriteAllBytes(Path.Combine("cursors",role+(ani?".ani":".cur")),ani?Ani(role):Cur(role,0));
        }
        foreach(string role in extras) File.WriteAllBytes(Path.Combine("extras",role+".cur"), Cur(role,0));
        ExportWeb();
        Preview(false);
        Preview(true);
    }
}
