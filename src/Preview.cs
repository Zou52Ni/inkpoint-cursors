using System;
using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Inkpoint {
    static void Text(string s, double x, double y, double size, Brush ink, bool title=false) {
        var fmt=new FormattedText(s,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,
            new Typeface(new FontFamily("Segoe UI, Microsoft YaHei UI"),FontStyles.Normal,
            title?FontWeights.SemiBold:FontWeights.Normal,FontStretches.Normal),size,ink,1.0);
        dc.DrawText(fmt,new Point(Math.Round(title?x:x-fmt.Width/2),y));
    }

    static void Preview(bool zh) {
        var system=(zh?"正常选择 帮助选择 后台运行 忙 精确选择 文本选择 手写 不可用 垂直调整 水平调整 对角调整一 对角调整二 移动 候选选择 链接选择 位置选择 人员选择":
            "Normal Help Working Busy Precision Text Handwriting Unavailable Vertical Horizontal Diagonal-1 Diagonal-2 Move Alternate Link Location Person").Split(' ');
        var web=(zh?"调整列宽 调整行高 放大 缩小 抓取 抓取中 单元格 竖排文本 复制 快捷方式 上下文菜单":
            "Column Row Zoom-in Zoom-out Grab Grabbing Cell Vertical-text Copy Alias Context-menu").Split(' ');
        var light=new SolidColorBrush(Color.FromRgb(248,249,250));
        var dark=new SolidColorBrush(Color.FromRgb(23,25,29));
        var gray=new SolidColorBrush(Color.FromRgb(78,87,98));
        var smoke=new SolidColorBrush(Color.FromRgb(204,213,223));
        var scene=new DrawingVisual();
        using(dc=scene.RenderOpen()) {
            dc.DrawRectangle(light,null,new Rect(0,0,1440,526));
            dc.DrawRectangle(dark,null,new Rect(0,526,1440,330));
            dc.DrawImage(ReadSize(File.ReadAllBytes("cursors/Arrow.cur"),96),new Rect(49,26,96,96));
            Text("Inkpoint",142,26,54,dark,true);
            Text(zh?"17 种 Windows 系统指针":"17 Windows cursors",1224,52,25,gray);
            dc.DrawLine(new Pen(new SolidColorBrush(Color.FromRgb(218,223,229)),1),new Point(64,129.5),new Point(1376,129.5));
            for (int i=0;i<roles.Length;i++) {
                int x=i<8?720+(2*i-7)*75:720+(i-12)*150;
                int top=i<8?160:343;
                string ext=i==2||i==3?".ani":".cur";
                dc.DrawImage(ReadSize(File.ReadAllBytes("cursors/"+roles[i]+ext),96),new Rect(x-48,top,96,96));
                Text(system[i].Replace('-',' '),x,top+105,20,dark);
            }
            Text(zh?"网页指针":"Web cursors",64,553,32,light,true);
            Text(zh?"11 种可选样式":"11 optional styles",1244,561,23,smoke);
            for (int i=0;i<extras.Length;i++) {
                int x=720+(i-5)*124;
                dc.DrawImage(ReadSize(File.ReadAllBytes("extras/"+extras[i]+".cur"),80),new Rect(x-40,623,80,80));
                Text(web[i].Replace('-',' '),x,712,17,light);
                dc.DrawImage(ReadSize(File.ReadAllBytes("extras/"+extras[i]+".cur"),48),new Rect(x-24,764,48,48));
            }
        }
        var bmp=new RenderTargetBitmap(1440,856,96,96,PixelFormats.Pbgra32);
        bmp.Render(scene);
        File.WriteAllBytes(zh?"docs/preview.zh-CN.png":"docs/preview.png",Png(bmp));
    }
}
