using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Top-down DIB shared by GDI+ and GDI. A complete opaque frame is sent to
// the window with one BitBlt instead of an extra GDI+ alpha conversion.
sealed class WindowSurface:IDisposable {
 [StructLayout(LayoutKind.Sequential)]
 struct Header {
  public uint size; public int width,height; public ushort planes,bits;
  public uint compression,imageSize; public int xppm,yppm; public uint used,important;
 }
 [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")]static extern IntPtr CreateDIBSection(IntPtr dc,ref Header info,uint mode,out IntPtr pixels,IntPtr section,uint offset);
 [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr image);
 [DllImport("gdi32.dll")]static extern bool BitBlt(IntPtr dest,int x,int y,int w,int h,IntPtr source,int sx,int sy,uint op);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr image);
 [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
 [DllImport("gdi32.dll")]static extern bool GdiFlush();
 IntPtr dc,image,prior,pixels;
 // The DIB is top-down, tightly packed 32 bpp. At this point the base
 // layer is opaque. Independent row ranges are joined before GDI+ resumes.
 static unsafe void Tint(IntPtr memory,int start,int end,uint opacity){
  uint* row=(uint*)memory;
  uint inverse=256-opacity,rb=0x110038u*opacity+0x800080u,green=0x1500u*opacity+0x8000u;
  for(int n=start;n<end;n++){
   uint c=row[n];
   row[n]=0xff000000u|((((c&0xff00ffu)*inverse+rb)>>8)&0xff00ffu)
    |((((c&0xff00u)*inverse+green)>>8)&0xff00u);
  }
 }
 public bool ShadeOutside(int x,int y,int d,byte alpha,int left,int top){
  if(prior==IntPtr.Zero||pixels==IntPtr.Zero)return false;
  int width=Frame.Width,right=width-left,bottom=Frame.Height-top;
  int l=Math.Min(right,Math.Max(left,x)),r=Math.Min(right,Math.Max(left,x+d));
  int parts=Math.Min(4,Environment.ProcessorCount);
  System.Threading.Tasks.Parallel.For(0,parts,part=>{
   int first=top+(bottom-top)*part/parts,last=top+(bottom-top)*(part+1)/parts;
   for(int j=first;j<last;j++){
    int row=j*width;
    if(j<y||j>=y+d)Tint(pixels,row+left,row+right,alpha);
    else{Tint(pixels,row+left,row+l,alpha);Tint(pixels,row+r,row+right,alpha);}
   }
  });
  return true;
 }
 // Undo a fraction of the existing blue tint inside a small soft-edged
 // disc. Only touch the already composited, opaque portion of this DIB.
 public unsafe void ReflectedLight(int cx,int cy,int radius,int alpha){
  if(prior==IntPtr.Zero||pixels==IntPtr.Zero||radius<1||alpha<1)return;
  int width=Frame.Width,edge=radius*radius;
  double strength=.64*alpha/(256-alpha);
  int left=Math.Max(0,cx-radius),right=Math.Min(width,cx+radius);
  int bottom=Math.Min(Frame.Height,cy+radius);
  for(int y=Math.Max(0,cy-radius);y<bottom;y++){
   int dy=y-cy;
   byte* p=(byte*)pixels+4*(y*width+left);
   for(int x=left;x<right;x++,p+=4){
    int dx=x-cx,inside=edge-dx*dx-dy*dy;
    if(inside<=0)continue;
    double f=(double)inside/edge;
    int k=(int)(strength*f*f*256);
    p[0]=(byte)Math.Max(0,Math.Min(255,p[0]+(((p[0]-56)*k)>>8)));
    p[1]=(byte)Math.Max(0,Math.Min(255,p[1]+(((p[1]-21)*k)>>8)));
    p[2]=(byte)Math.Max(0,Math.Min(255,p[2]+(((p[2]-17)*k)>>8)));
   }
  }
 }
 public Bitmap Frame{get;private set;}
 public WindowSurface(int w,int h){
  var info=new Header{size=40,width=w,height=-h,planes=1,bits=32};
  try{
   dc=CreateCompatibleDC(IntPtr.Zero);
   if(dc!=IntPtr.Zero){
    image=CreateDIBSection(dc,ref info,0,out pixels,IntPtr.Zero,0);
    if(image!=IntPtr.Zero){
     prior=SelectObject(dc,image);
     if(prior!=IntPtr.Zero)Frame=new Bitmap(w,h,4*w,PixelFormat.Format32bppPArgb,pixels);
    }
   }
   if(Frame==null)Frame=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
  }catch{Dispose();throw;}
 }
 public void Present(Graphics dest){
  bool copied=false;
  if(prior!=IntPtr.Zero){
   IntPtr target=dest.GetHdc();
   try{
    copied=BitBlt(target,0,0,Frame.Width,Frame.Height,dc,0,0,0x00CC0020);
    GdiFlush();
   }finally{dest.ReleaseHdc(target);}
  }
  if(!copied)dest.DrawImageUnscaled(Frame,0,0);
 }
 public void Dispose(){
  pixels=IntPtr.Zero;
  if(Frame!=null){Frame.Dispose();Frame=null;}
  if(prior!=IntPtr.Zero)SelectObject(dc,prior);
  if(image!=IntPtr.Zero)DeleteObject(image);
  if(dc!=IntPtr.Zero)DeleteDC(dc);
  prior=image=dc=IntPtr.Zero;
 }
}
