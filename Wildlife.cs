using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Game {
 // Body anchors in a 640 x 640 reference grid. Keep the thorax in place
 // while the hand-drawn wing silhouettes change between frames.
 static readonly int[,] AnchorX = {
  {89,249,406,566}, {91,249,409,574}, {93,249,407,570}, {80,241,401,560}
 };
 static readonly int[,] AnchorY = {
  {96,96,96,96}, {268,268,268,268}, {415,415,415,415}, {567,567,567,567}
 };
 static readonly int[] Beat={0,1,2,3,2,1};
 static readonly double[] WingRate={2.1,1.35,1.08,2.7};
 readonly Bitmap[,] visitors=new Bitmap[4,4];

 void LoadWildlife(){
  using(var sheet=Read("wildlife"))
  using(var attr=new ImageAttributes()){
   var mask=new ColorMatrix();
   mask.Matrix33=1.15f;mask.Matrix43=-.15f;
   attr.SetColorMatrix(mask);
   int[] rows={0,164,317,481,640};
   for(int species=0;species<4;species++)
   for(int pose=0;pose<4;pose++){
    int left=pose*160,top=rows[species],height=rows[species+1]-top;
    var pic=new Bitmap(192,224,PixelFormat.Format32bppPArgb);
    visitors[species,pose]=pic;
    using(var brush=Graphics.FromImage(pic)){
     brush.InterpolationMode=InterpolationMode.HighQualityBicubic;
     float f=sheet.Width/640f;
     var bounds=new Rectangle(96+left-AnchorX[species,pose],112+top-AnchorY[species,pose],160,height);
     brush.DrawImage(sheet,bounds,(int)(left*f),(int)(top*f),(int)(160*f),(int)(height*f),GraphicsUnit.Pixel,attr);
    }
   }
  }
  Disposed+=(sender,args)=>{foreach(Bitmap frame in visitors)frame.Dispose();};
 }

 // 0 kingfisher, 1 monarch, 2 luna moth, 3 honeybee.
 void Fly(int species,double cx,double cy,double rx,double ry,int size,double phase){
  double pace=species==0?.58:species==3?1.27:.73;
  double u=t*pace+phase;
  double x=cx+rx*Math.Sin(u);
  double y=cy+ry*(.68*Math.Sin(2*u+.4)+.32*Math.Cos(3*u+phase));
  double vx=Math.Cos(u);
  int pose=Beat[(int)((t*WingRate[species]+phase)*Beat.Length)%Beat.Length];
  // The bird glides between beats. Bees hover at the hive entrance.
  if(species==0&&Math.Abs(vx)>.83)pose=2;
  if(species==2)Glow(x,y,30,0x68dfec,67);
  var state=g.Save();
  g.TranslateTransform((float)x,(float)y);
  float scale=size/152f;
  g.ScaleTransform(vx<0?-scale:scale,scale);
  g.RotateTransform((float)(8*Math.Cos(2*u+.4)));
  g.DrawImage(visitors[species,pose],-96,-112,192,224);
  g.Restore(state);
 }
 void GardenVisitors(){
  bool daylight=s.Sun>.35;
  if(daylight&&s.Climate[5]>37.5)
   Fly(0,s.West[5]>=s.East[5]?637:927,243,156,40,63,.75);
  if(daylight&&s.Climate[2]>44)
   Fly(1,s.West[2]>=s.East[2]?711:1030,406,71,26,41,2.6);
  if(!daylight&&s.Climate[3]>35)
   Fly(2,s.West[3]>=s.East[3]?732:1006,401,85,33,48,1.8);
  if(s.Sites[3]>=0){
   var p=Expansion.Lots[s.Sites[3]];
   Fly(daylight?1:2,p.X,p.Y-82,39,19,33,4.2);
  }
 }
 void ForestVisitors(){
  if(s.Sun>.24)Fly(3,1281,249,39,22,32,.8);
  if(s.Reward){
   if(s.Sun>.35)Fly(1,387,498,61,23,42,2.4);
   else Fly(2,1149,407,57,38,46,3.8);
  }else if(s.Song)Fly(2,1149,407,57,38,43,3.8);
 }
 void FlowerBorders(){
  // Leave the central path open and group flowers along the cliff.
  int beds=Math.Min(4,(s.Flowers+2)/3);
  for(int j=0;j<beds;j++){
   int x=Island.Farm[2+j%2+4*(j/2)].X-22;
   for(int k=0;k<3;k++)Sprite(k==1?11:9,x+22*k,635+6*Math.Cos(j+k),27+4*k);
  }
  if(s.Stage!=6)return;
  for(int j=0;j<2;j++)for(int k=0;k<4;k++)
   Sprite(k%2==0?25:11,1034+j*173+k*21,366+6*Math.Sin(k),35+5*(k%2));
 }
}
