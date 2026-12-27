using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Game {
 // Bake a muted undergrowth palette into the scenery once. Sprites and interface
 // keep their own ink colours, and the time of day affects the whole clearing.
 Bitmap Woodland(Bitmap source){
  return ToneScene(source,new ColorMatrix(new[]{
    new[]{.65f,.077f,.075f,0,0},
    new[]{.196f,.795f,.19f,0,0},
    new[]{.04f,.04f,.667f,0,0},
    new[]{0f,0f,0f,1f,0f},
    new[]{.04f,.055f,.077f,0,1f}}));
 }
 Bitmap ToneScene(Bitmap source,ColorMatrix grade){
  var result=new Bitmap(1440,810,PixelFormat.Format32bppPArgb);
  using(var dc=Graphics.FromImage(result))using(var attr=new ImageAttributes()){

   attr.SetColorMatrix(grade);
   dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
   dc.DrawImage(source,new Rectangle(0,0,1440,810),0,0,source.Width,source.Height,GraphicsUnit.Pixel,attr);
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
