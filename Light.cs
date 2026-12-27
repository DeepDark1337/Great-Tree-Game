using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Game {
 // Bake a muted undergrowth palette into the scenery once. Sprites and interface
 // keep their own ink colours, and the time of day affects the whole clearing.
 Bitmap Woodland(Bitmap source){
  var result=ToneScene(source,new ColorMatrix(new[]{
    new[]{.65f,.077f,.075f,0,0},
    new[]{.196f,.795f,.19f,0,0},
    new[]{.04f,.04f,.667f,0,0},
    new[]{0f,0f,0f,1f,0f},
    new[]{.04f,.055f,.077f,0,1f}}),true);
  ForestInk(result);
  return result;
 }
 // Restore fine line contrast once, before the only scale to the window.
 // A bounded luminance correction preserves the existing palette at sharp edges.
 static unsafe void ForestInk(Bitmap map){
  var area=new Rectangle(0,0,map.Width,map.Height);
  int width=map.Width,height=map.Height;
  var bits=map.LockBits(area,ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
  try{
   var light=new byte[width*height];
   for(int y=0;y<height;y++){
    byte* p=(byte*)bits.Scan0+y*bits.Stride;
    for(int x=0;x<width;x++,p+=4)light[y*width+x]=(byte)((p[0]+5*p[1]+2*p[2])>>3);
   }
   for(int y=1;y<height-1;y++){
    byte* p=(byte*)bits.Scan0+y*bits.Stride+4;
    for(int x=1;x<width-1;x++,p+=4){
     int k=y*width+x;
     int edge=4*light[k]-light[k-1]-light[k+1]-light[k-width]-light[k+width];
     int delta=Math.Max(-18,Math.Min(18,edge/4));
     for(int c=0;c<3;c++)p[c]=(byte)Math.Max(0,Math.Min(255,p[c]+delta));
    }
   }
  }finally{map.UnlockBits(bits);}
 }
 Bitmap ToneScene(Bitmap source,ColorMatrix grade,bool native=false){
  var result=new Bitmap(native?source.Width:1440,native?source.Height:810,PixelFormat.Format32bppPArgb);
  using(var dc=Graphics.FromImage(result))using(var attr=new ImageAttributes()){

   attr.SetColorMatrix(grade);
   dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
   dc.DrawImage(source,new Rectangle(0,0,result.Width,result.Height),0,0,source.Width,source.Height,GraphicsUnit.Pixel,attr);
  }
  return result;
 }
 // The night veil fades around the traveller. Drawing it on the sorted scene keeps
 // the hero behind lamps, plants and fences even at night.
 void Dusk(double darkness){
  long begin=measuring?System.Diagnostics.Stopwatch.GetTimestamp():0;
  NightShade(darkness);
  if(measuring)lightTicks+=System.Diagnostics.Stopwatch.GetTimestamp()-begin;
 }
 // The lamp clips to the leather bag, so both hands stay free for tools.
 static readonly int[] hipX={-14,-14,-15,-15,-16,-15,-16,-15,14,14,14,14,
  -14,-14,-14,-14,-14,-14,-15,-15,-19,-18,-12,-14};
 static readonly int[] hipY={45,45,43,38,44,44,44,44,46,46,46,46,47,47,47,47,
  43,43,42,38,26,26,45,24};
 void TrailLight(int pose){
  double power=1-s.Sun;
  if(power<.02)return;
  int side=hero.Mirror?-1:1;
  double swing=hero.Walking?Math.Sin(hero.Distance*Math.PI/63)*2:0;
  int x=(int)(s.X+side*(hipX[pose]+swing)),y=(int)(s.Y-hero.Lift-hipY[pose]);
  Glow(x,y,65,0xffac47,(int)(power*80));
  if(power>.15)Detail(Lantern,x,y+12,14,25);
  Glow(x,y+2,21,0xffb54a,(int)(power*155));
  Glow(x,y+2,8,0xffedb5,(int)(power*210));
 }
}
