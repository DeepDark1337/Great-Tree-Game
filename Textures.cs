using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;

partial class Game {
 // Device-size textures. The key includes dimensions and orientation so
 // animations, mirrored sprites and individual growth stages cannot alias.
 readonly Dictionary<long,Bitmap> textures=new Dictionary<long,Bitmap>();
 readonly Queue<long> textureOrder=new Queue<long>();
 long texturePixels;
 const int PixelBudget=12*1024*1024;
 float zoom,ox,oy;
 void DropTextures(){
  foreach(var b in textures.Values)b.Dispose();
  textureOrder.Clear();textures.Clear();texturePixels=0;
  if(veil!=null){veil.Dispose();veil=null;}
 }
 Bitmap Keep(long key,Bitmap image){
  texturePixels+=image.Width*image.Height;
  while(texturePixels>PixelBudget&&textureOrder.Count>0){
   long old=textureOrder.Dequeue();
   var b=textures[old];textures.Remove(old);
   texturePixels-=b.Width*b.Height;b.Dispose();
  }
  textures.Add(key,image);textureOrder.Enqueue(key);return image;
 }
 // DrawImageUnscaled must run in device coordinates. Keep the same clip
 // so content cannot leak into letterbox bars.
 void Blit(Bitmap image,int x,int y){
  g.ResetTransform();
  g.DrawImageUnscaled(image,x,y);
  g.TranslateTransform(ox,oy);g.ScaleTransform(zoom,zoom);
 }
 void Stamp(int id,Bitmap src,float x,float y,float w,float h){
  if(g!=canvas){g.DrawImage(src,x,y,w,h);return;}
  bool flip=w<0;
  if(flip){x+=w;w=-w;}
  int width=Math.Max(1,(int)Math.Round(w*zoom)),height=Math.Max(1,(int)Math.Round(h*zoom));
  long key=((long)id<<33)|((flip?1L:0)<<32)|((long)width<<16)|(uint)height;
  Bitmap b;
  if(!textures.TryGetValue(key,out b)){
   b=new Bitmap(width,height,PixelFormat.Format32bppPArgb);
   using(var dc=Graphics.FromImage(b)){
    dc.PixelOffsetMode=PixelOffsetMode.HighQuality;
    if(id>=700&&id<728)dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
    dc.DrawImage(src,flip?width:0,0,flip?-width:width,height);
   }
   Keep(key,b);
  }
  Blit(b,(int)Math.Round(ox+x*zoom),(int)Math.Round(oy+y*zoom));
 }
 void Glow(double x,double y,int radius,int c,int op){
  if(op<=0)return;
  int r=Math.Max(1,(int)Math.Round(radius*zoom));
  int alpha=Math.Min(255,((op+3)/6)*6);
  if(alpha==0)return;
  long key=long.MinValue|((long)r<<32)|((long)alpha<<24)|(uint)c;
  Bitmap b;
  if(!textures.TryGetValue(key,out b)){
   b=new Bitmap(2*r,2*r,PixelFormat.Format32bppPArgb);
   using(var dc=Graphics.FromImage(b))using(var p=new GraphicsPath()){
    p.AddEllipse(0,0,2*r,2*r);
    using(var brush=new PathGradientBrush(p){CenterColor=RGB(c,alpha),SurroundColors=new[]{RGB(c,0)}})dc.FillPath(brush,p);
   }
   Keep(key,b);
  }
  Blit(b,(int)Math.Round(ox+x*zoom)-r,(int)Math.Round(oy+y*zoom)-r);
 }
 Bitmap veil;
 int veilAlpha;
 void NightShade(double darkness){
  int alpha=(int)(darkness*123);
  if(alpha<1)return;
  int cx=(int)(ox+s.X*zoom),cy=(int)(oy+(s.Y-56)*zoom),r=(int)(153*zoom);
  int d=2*r,x=cx-r,y=cy-r;
  if(veil==null||veilAlpha!=alpha){
   if(veil==null)veil=new Bitmap(d,d,PixelFormat.Format32bppPArgb);
   using(var dc=Graphics.FromImage(veil))using(var path=new GraphicsPath()){
    path.AddRectangle(new Rectangle(0,0,d,d));
    dc.CompositingMode=CompositingMode.SourceCopy;
    using(var fade=new PathGradientBrush(path)){
     fade.CenterPoint=new PointF(r,r);
     fade.InterpolationColors=new ColorBlend{
      Positions=new[]{0f,.14f,.37f,.69f,1f},
      Colors=new[]{RGB(0x111538,alpha),RGB(0x111538,alpha),RGB(0x111538,(int)(alpha*.79)),
                   RGB(0x111538,(int)(alpha*.19)),RGB(0x111538,(int)(alpha*.12))}};
     dc.FillRectangle(fade,0,0,d,d);
    }
   }
   veilAlpha=alpha;
  }
  var state=g.Save();
  g.ResetTransform();g.SmoothingMode=SmoothingMode.None;
  int w=frame.Width,h=frame.Height;
  canvas.Flush(FlushIntention.Sync);
  if(!surface.ShadeOutside(x,y,d,(byte)alpha,(int)Math.Round(ox),(int)Math.Round(oy)))
  using(var brush=new SolidBrush(RGB(0x111538,alpha))){
   if(y>0)g.FillRectangle(brush,0,0,w,y);
   if(y+d<h)g.FillRectangle(brush,0,y+d,w,h-y-d);
   if(x>0)g.FillRectangle(brush,0,y,x,d);
   if(x+d<w)g.FillRectangle(brush,x+d,y,w-x-d,d);
  }
  g.DrawImageUnscaled(veil,x,y);
  g.Restore(state);
  // A soft pool of reflected light keeps the face readable without drawing
  // a second copy of the character on top of a passing hero.
  Point p=Island.Spots[residentSpot[s.Realm]];
  double falloff=Math.Min(1,(Island.Dist(s.X,s.Y,p)-96)/95);
  if(falloff>0){
   canvas.Flush(FlushIntention.Sync);
   int high=s.Realm==2||s.Realm==3?49:73;
   surface.ReflectedLight((int)(ox+p.X*zoom),(int)(oy+(p.Y-high)*zoom),
    (int)(99*zoom),(int)(alpha*falloff));
  }
 }
}
