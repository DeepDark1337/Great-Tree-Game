using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Game {
 const int Neva=0,Mira=1,Leia=2,Host=3,Una=4,Nori=5,Lior=6;
 static readonly int[] localResident={Mira,Neva,Una,Nori,Leia,Host};
 static readonly int[] residentSpot={Island.Mira,1,4,4,4,3};
 readonly Bitmap[,] residentFrames=new Bitmap[7,4];
 // Foot anchors on the character sheets, breast for the owl and body centre for flyers.
 static readonly int[,] anchorX={
  {195,579,963,1347},{194,578,962,1346},
  {210,562,947,1334},{201,566,936,1323},
  {237,604,969,1342},{203,582,956,1332},{217,582,969,1337}};
 static readonly int[,] anchorY={
  {491,491,491,491},{1009,1009,1009,1009},
  {485,485,485,485},{999,999,999,999},
  {311,311,310,311},{637,637,637,637},{974,974,974,974}};
 static readonly int[] cellTop={0,501,0,505,0,326,661};
 static readonly int[] cellEnd={501,1024,505,1024,326,661,1024};
 static readonly int[] bodyHeight={476,499,466,478,280,300,300};
 void LoadResidents(){
  string[] names={"villagers","hosts","spirits"};
  for(int sheet=0;sheet<3;sheet++)using(var art=Read(names[sheet])){
   for(int id=sheet*2;id<(sheet==2?7:sheet*2+2);id++)for(int k=0;k<4;k++){
    int x=k*384,y=cellTop[id],h=cellEnd[id]-y;
    float scale=240f/bodyHeight[id];
    var tile=residentFrames[id,k]=new Bitmap(id<4?256:400,288,PixelFormat.Format32bppPArgb);
    using(var dc=Graphics.FromImage(tile)){
     dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
     dc.PixelOffsetMode=PixelOffsetMode.HighQuality;
     var dest=new RectangleF(tile.Width/2+(x-anchorX[id,k])*scale,263+(y-anchorY[id,k])*scale,384*scale,h*scale);
     dc.DrawImage(art,dest,new RectangleF(x,y,384,h),GraphicsUnit.Pixel);
    }
    LiftMidtones(tile,id<4?18:7);
   }
  }
  Disposed+=(sender,args)=>{foreach(var tile in residentFrames)tile.Dispose();};
 }
 double villageTime,greeting;
 int lastRealm=-1;
 bool nearby,faceLeft;
 void AdvanceResidents(double dt){
  villageTime+=dt;
  Point p=Island.Spots[residentSpot[s.Realm]];
  double distance=Island.Dist(s.X,s.Y,p);
  if(lastRealm!=s.Realm){
   nearby=false;greeting=0;lastRealm=s.Realm;faceLeft=s.X<p.X;
  }
  greeting=Math.Max(0,greeting-dt);
  if(distance>240)nearby=false;
  if(!nearby&&distance<182){nearby=true;greeting=1.38;}
  if(Math.Abs(s.X-p.X)>42)faceLeft=s.X<p.X;
 }
 static int BeatWing(double time){
  int phase=(int)(time*6)%6;
  return phase<=3?phase:6-phase;
 }
 static int ResidentPose(int id,double time,double hello){
  if(id==Lior||id==Nori)return BeatWing(time*(id==Lior?1.7:.68));
  if(hello>0)return hello>1.17||hello<.22?2:3;
  double phase=(time+id*.91)%(8.6+id*.34);
  if(phase<.16||phase>4.26&&phase<4.42)return 1;
  if(phase>6&&phase<7.32){
   if(id==Neva||id==Mira)return 2;
   return phase<6.24||phase>7.06?2:3;
  }
  return 0;
 }
 void Resident(int id,int x,int y,int height,bool portraitView=false){
  bool local=id==localResident[s.Realm]&&!portraitView;
  double clock=portraitView?t:villageTime;
  double hello=local?greeting:portraitView&&clock%5<1.38?1.38-clock%5:0;
  int pose=ResidentPose(id,clock,hello);
  bool left=!portraitView&&(local&&lastRealm==s.Realm?faceLeft:s.X<x);
  bool flip=id==Nori?!left:left;
  bool airborne=id==Leia||id==Nori||id==Lior;
  double lift=airborne?(portraitView?0:8)+Math.Sin(clock*(id==Nori?1.7:2.6)+id)*(portraitView?2:5):0;
  if(!portraitView&&id!=Lior)Shadow(x,y,airborne?48:57);
  if(id==Host){
   int lx=pose==3?89:pose==2?98:94,ly=pose==3?352:pose==2?258:174;
   Glow(x+(left?-1:1)*lx*height/478,y-ly*height/478,height/3,0xffbb4e,112);
  }
  var tile=residentFrames[id,pose];
  float scale=height/240f;
  float sy=scale*(airborne?1f:1f+.009f*(float)Math.Sin(clock*2.35+id));
  float width=scale*tile.Width;
  Stamp(700+id*4+pose,tile,x+(flip?.5f:-.5f)*width,(float)(y-lift)-263*sy,flip?-width:width,tile.Height*sy);
 }
}
