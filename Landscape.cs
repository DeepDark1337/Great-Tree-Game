using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Game {
 const int Soil=38, FenceIvy=39, FenceDaisy=40, Stones=41, Daisies=42,
  Lupines=43,Ferns=44,Trough=45,Lantern=46,FireCap=47,DampSoil=51;
 // The frame and soil share an anchor so watering cannot move the timber border.
 void LoadLandscape(){
  using(var src=Read("farmDetails")){
   int[][] boxes={new[]{16,139,394,192},new[]{431,119,389,222},new[]{848,119,390,222},
    new[]{26,512,365,234},new[]{435,498,376,258},new[]{858,462,369,304},
    new[]{27,902,370,263},new[]{422,922,410,238},new[]{947,859,183,341}};
   for(int i=0;i<boxes.Length;i++){
    var b=boxes[i];a[Soil+i]=src.Clone(new Rectangle(b[0],b[1],b[2],b[3]),PixelFormat.Format32bppPArgb);
   }
  }
  using(var src=Read("caps")){
   int[][] boxes={new[]{86,43,452,545},new[]{718,76,446,509},new[]{70,685,470,484},new[]{699,716,475,448}};
   for(int i=0;i<4;i++){var b=boxes[i];a[FireCap+i]=src.Clone(new Rectangle(b[0],b[1],b[2],b[3]),PixelFormat.Format32bppPArgb);}
  }
  a[DampSoil]=new Bitmap(a[Soil]);
  using(var dc=Graphics.FromImage(a[DampSoil]))
  using(var wet=new SolidBrush(RGB(0x191932,117))){
   dc.SmoothingMode=SmoothingMode.AntiAlias;
   dc.FillPolygon(wet,new[]{new Point(92,45),new Point(310,45),new Point(330,120),new Point(69,120)});
  }
  LoadPlots();
  Disposed+=(sender,args)=>{for(int i=Soil;i<=DampSoil;i++)a[i].Dispose();};
 }
 void Detail(int id,int x,int y,int w,int h,bool flip=false){
  if(id==FenceIvy||id==FenceDaisy||id==Trough)Ground(id,x,y,w,h,flip);
  Stamp(100+id,Miniature(id,h*2),x+(flip?w/2:-w/2),y-h,flip?-w:w,h);
 }
 void Plot(int i,bool wet){
  var p=Island.Spots[i];
  int x=p.X,y=p.Y;
  Stamp(500+i+(wet?8:0),plots[i,wet?1:0],x-FrameW/2,y-FrameH/2,FrameW,FrameH);
 }
 void HighlightPlot(int i){
   using(var pen=new Pen(RGB(0xffe6aa,220),2.5f){LineJoin=LineJoin.Round})
    g.DrawPolygon(pen,rims[i]);
 }
 void Pave(){
  using(var dc=Graphics.FromImage(land))
  using(var attr=new ImageAttributes()){
   var m=new ColorMatrix();m.Matrix33=.46f;attr.SetColorMatrix(m);
   dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
   var tile=a[Stones];
   int[][] patches={new[]{523,343,75,31},new[]{574,365,76,33},new[]{634,384,68,27},
    new[]{1072,353,79,31},new[]{1020,376,70,30},new[]{370,512,66,29},new[]{433,529,77,32}};
   foreach(var p in patches)dc.DrawImage(tile,new Rectangle(p[0],p[1],p[2],p[3]),0,0,tile.Width,tile.Height,GraphicsUnit.Pixel,attr);
   // Bed positions are fixed. Bake the contact shade once, below both soil states.
   for(int i=0;i<8;i++)using(var mask=Footprint(plots[i,0])){
    var p=Island.Farm[i];
    dc.DrawImage(mask,p.X-mask.Width/4f,p.Y+FrameH/2+(ShadowPad-mask.Height)/2f,mask.Width/2f,mask.Height/2f);
   }
  }
 }
 void PathsAndPen(){
  // Small patches of paving follow the worn grass. Keep the centre clear for movement.

  Detail(Ferns,248,492,68,43);
  Detail(Lupines,242,533,75,59);
  Detail(Daisies,565,511,61,44);
  Detail(Ferns,588,485,53,35,true);
  Detail(Daisies,488,350,48,32);
  Detail(Lupines,663,361,61,50);
  Detail(Ferns,1116,598,61,39);
  Detail(Trough,314,453,90,46);
  for(int j=0;j<3;j++)Detail(j==1?FenceDaisy:FenceIvy,313+j*92,435,117,54,j==2);
  // Side rails run away from the viewer.
  foreach(int x in new[]{267,543}){
   var tile=Miniature(FenceIvy,116);
   int side=x==267?-1:1;
   g.DrawImage(tile,new[]{new Point(x-9*side,370),new Point(x-9*side,472),new Point(x+9*side,433)});
  }
 }
 void FrontFence(){
  Detail(FenceDaisy,302,526,99,51);
  Detail(FenceIvy,509,526,101,51,true);
 }
}
