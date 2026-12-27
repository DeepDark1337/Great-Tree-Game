using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;

partial class Game {
 // Small moving subjects get a feathered contact patch. The perimeter is
 // transparent so it blends with the local ground colour even on snow.
 readonly Bitmap contact=ContactPatch();
 readonly Dictionary<int,Bitmap> footprints=new Dictionary<int,Bitmap>();
 static Bitmap ContactPatch(){
  var b=new Bitmap(96,36,PixelFormat.Format32bppPArgb);
  for(int j=0;j<b.Height;j++)for(int i=0;i<b.Width;i++){
   double x=(i-47.5)/22,y=(j-17.5)/7.6;
   int alpha=(int)(64*Math.Exp(-x*x-y*y));
   b.SetPixel(i,j,RGB(0x291e32,alpha));
  }
  return b;
 }
 void Shadow(double x,double y,double width){
  float w=(float)width*1.35f,h=w*.34f;
  g.DrawImage(contact,(float)x-w/2,(float)y-h*.56f,w,h);
 }
 // Trace only the lowest opaque edge of each column. One short soft band
 // hugs the sill, a second broader band falls off across the ground.
 const int ShadowPad=24;
 static readonly double[] penumbra=BuildPenumbra();
 static double[] BuildPenumbra(){
  var values=new double[41*29];int k=0;
  for(int j=-12;j<=16;j++)for(int i=-18;i<=22;i++){
   double inner=10.4*Math.Exp(-(i*i/19.0+j*j/12.0));
   double outer=1.88*Math.Exp(-((i-3)*(i-3)/94.0+(j-2)*(j-2)/51.0));
   values[k++]=inner+outer;
  }
  return values;
 }
 static Bitmap Footprint(Bitmap art){
  int w=art.Width,h=art.Height,depth=Math.Max(8,h/4);
  var b=new Bitmap(w+ShadowPad*2,depth+ShadowPad*2,PixelFormat.Format32bppPArgb);
  double[] field=new double[b.Width*b.Height];
  for(int x=0;x<w;x++){
   int y=h-1;
   while(y>=h-depth&&art.GetPixel(x,y).A<90)y--;
   if(y<h-depth)continue;
   double weight=Math.Min(1,(y-h+depth+1)*2.5/depth);
   int pos=(y-h+depth+ShadowPad)*b.Width+ShadowPad+x;
   int sample=0;
   for(int j=-12;j<=16;j++)for(int i=-18;i<=22;i++)
    field[pos+j*b.Width+i]+=penumbra[sample++]*weight;
  }
  for(int k=0;k<field.Length;k++)if(field[k]>=1)
   b.SetPixel(k%b.Width,k/b.Width,RGB(0x231c2d,(int)Math.Min(114,field[k])));
  return b;
 }
 void Ground(int id,int x,int y,int w,int h,bool flip=false){
  Bitmap mask;
  if(!footprints.TryGetValue(id,out mask)){
   using(var sample=new Bitmap(a[id],Math.Max(1,144*a[id].Width/a[id].Height),144))
    mask=footprints[id]=Footprint(sample);
  }
  float sx=(float)w/(mask.Width-2*ShadowPad),sy=h/144f;
  float mw=mask.Width*sx,mh=mask.Height*sy;
  g.DrawImage(mask,x+(flip?.5f:-.5f)*mw,y+ShadowPad*sy-mh,flip?-mw:mw,mh);
 }
 void Grounded(int id,int x,int y,int h){
  Ground(id,x,y,h*a[id].Width/a[id].Height,h);
  Sprite(id,x,y,h);
 }
 void ReleaseGround(){
  contact.Dispose();
  foreach(var mask in footprints.Values)mask.Dispose();
 }
}
