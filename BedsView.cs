using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Perspective in world coordinates is independent of the window size.
// Both sides of all eight boxes point at (851,-412). Keep the original
// bed indices so stored crops, greenhouse zones and irrigation stay paired.
static class BedsView {
 const int Center=851,Horizon=-412,FarRow=478;
 public static double Scale(double y){return (y-Horizon)/(FarRow-Horizon);}
 public static double Axis(int i,double y){
  int column=(i/4)*2+i%2;
  return Center+(2*column-3)*58*Scale(y);
 }
 public static Point Anchor(int i){
  int y=FarRow+89*(i/2%2);
  return new Point((int)Math.Round(Axis(i,y)),y);
 }
 public static bool Contains(int id,double x,double y,bool picking){
  double dy=y-Island.Farm[id].Y;
  if(dy < (picking?-31:-23)||dy > (picking?36:30))return false;
  double plane=Math.Min(y,Island.Farm[id].Y+12);
  return Math.Abs(x-Axis(id,plane))<Scale(plane)*(picking?52:49);
 }
 public static bool Blocks(double x,double y){
  for(int i=0;i<8;i++)if(Contains(i,x,y,false))return true;
  return false;
 }
 public static PointF Corner(int i,int side,int end){
  int y=Island.Farm[i].Y+(end<0?-24:11);
  return new PointF((float)(Axis(i,y)+side*44*Scale(y)),y);
 }
 // An old save may be in a gap that has since moved. Snap just that
 // position to the closest free row, leaving normal saved positions intact.
 public static void RestorePosition(Save state){
  if(state.Forest||!Blocks(state.X,state.Y))return;
  for(int d=1;d<=60;d++){
   if(Island.Free(state.X,state.Y-d)){state.Y-=d;return;}
   if(Island.Free(state.X,state.Y+d)){state.Y+=d;return;}
  }
 }
}

partial class Game {
 const int FrameW=160,FrameH=84;
 readonly Bitmap[,] plots=new Bitmap[8,2];
 readonly PointF[][] rims=new PointF[8][];
 // Calibrate the painting to the four timber posts, removing the perspective
 // already present in the sprite before projecting it onto the garden plane.
 // The front board is vertical, so stop projecting at its top edge.
 Bitmap ProjectBed(int id,Bitmap tile){
  var center=Island.Farm[id];
  const int w=FrameW*3,h=FrameH*3;
  var result=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
  var data=tile.LockBits(new Rectangle(0,0,tile.Width,tile.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
  int[] source=new int[data.Stride/4*tile.Height],pixels=new int[w*h];
  int stride=data.Stride/4;
  try{Marshal.Copy(data.Scan0,source,0,source.Length);}finally{tile.UnlockBits(data);}
  for(int row=0;row<h;row++){
   double dy=(row+.5)/3-FrameH/2;
   double v=(dy+24)/35;
   double sy=23+92*v;
   if(sy<0||sy>=tile.Height)continue;
   double u=Math.Min(1,Math.Max(0,v)),y=center.Y-24+35*u;
   double origin=BedsView.Axis(id,y)-center.X;
   double span=(116+30*u)/(44*BedsView.Scale(y));
   for(int col=0;col<w;col++){
    double sx=203-4*u+((col+.5)/3-FrameW/2-origin)*span;
    if(sx>=0&&sx<tile.Width)pixels[row*w+col]=source[(int)sy*stride+(int)sx];
   }
  }
  var output=result.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
  try{Marshal.Copy(pixels,0,output.Scan0,pixels.Length);}finally{result.UnlockBits(output);}
  using(result){
   var ready=new Bitmap(FrameW*2,FrameH*2,PixelFormat.Format32bppPArgb);
   using(var dc=Graphics.FromImage(ready)){
    dc.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
    dc.DrawImage(result,0,0,ready.Width,ready.Height);
   }
   return ready;
  }
 }
 void LoadPlots(){
  for(int i=0;i<8;i++){
   plots[i,0]=ProjectBed(i,a[Soil]);plots[i,1]=ProjectBed(i,a[DampSoil]);
   rims[i]=new[]{BedsView.Corner(i,-1,-1),BedsView.Corner(i,1,-1),
                 BedsView.Corner(i,1,1),BedsView.Corner(i,-1,1)};
  }
  Disposed+=(sender,args)=>{foreach(var plot in plots)plot.Dispose();};
 }
}
