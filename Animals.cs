using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Game {
 readonly AnimalMotion[] motion={new AnimalMotion(0),new AnimalMotion(1),new AnimalMotion(2),new AnimalMotion(3)};
 readonly Bitmap[,] animalFrames=new Bitmap[4,8];
 double animalClock;
 // Pivots under the rib cage in the artist's 640x320 layout.
 static readonly int[,] footX={
  {78,235,395,554,81,238,394,552},
  {86,244,400,563,84,245,404,565},
  {85,242,400,561,80,240,403,563},
  {102,260,420,578,99,249,410,561}};
 static readonly int[,] footY={
  {140,135,133,109,294,298,298,296},
  {130,129,129,129,289,289,289,282},
  {122,122,122,122,282,282,284,279},
  {125,124,125,116,284,283,290,286}};
 void LoadAnimalFrames(){
  string[] names={"plush","fleece","ember","ochre"};
  using(var attr=new ImageAttributes()){
   var mask=new ColorMatrix();mask.Matrix33=1.20f;mask.Matrix43=-.20f;attr.SetColorMatrix(mask);
   for(int id=0;id<4;id++)using(var art=Read(names[id])){
    for(int k=0;k<8;k++){
     int x=(k%4)*160,y=k/4*160;
     var canvas=new Bitmap(224,176,PixelFormat.Format32bppPArgb);
     animalFrames[id,k]=canvas;
     using(var dc=Graphics.FromImage(canvas)){
      dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
      dc.PixelOffsetMode=PixelOffsetMode.HighQuality;
      var rect=new Rectangle(112+x-footX[id,k],152+y-footY[id,k],160,160);
      dc.DrawImage(art,rect,x*art.Width/640,y*art.Height/320,art.Width/4,art.Height/2,GraphicsUnit.Pixel,attr);
     }
    }
   }
  }
  Disposed+=(sender,args)=>{foreach(var frame in animalFrames)frame.Dispose();};
 }
 void AdvanceAnimals(double dt){
  animalClock+=dt;
  if(s.Forest)return;
  bool night=s.Sun<.16&&s.Climate[3]<35;
  for(int id=0;id<4;id++){
   var pet=s.Pets[id];
   if(id>=2&&!pet.Home)continue;
   var m=motion[id];
   if(approach!=id&&hero.Pet!=id||id==0&&m.Lift>0)m.Tick(dt,pet.Home,night);
   else if(id==0)m.Frame=0;
   else if(m.Lift>0)m.Frame=AnimalMotion.Beat(id,animalClock);
   pet.X=m.X;pet.Y=m.Y-m.Lift;
  }
 }
 void Animal(int id,int pose,double x,double y,double lift,bool left,double scale=1){
  float size=(float)(scale*(id==0?.56:id==1?.645:id==2?.61:.655));
  Shadow(x,y,(id==0?52:68)*scale*(1-Math.Min(.34,lift*.008)));
  var state=g.Save();
  g.TranslateTransform((float)x,(float)(y-lift));
  g.ScaleTransform(left?-size:size,size);
  g.DrawImage(animalFrames[id,pose],-112,-152,224,176);
  g.Restore(state);
 }
 void QueueAnimals(Action<double,Action> add){
  foreach(var current in motion){
   var m=current;
   if(m.Id>=2&&!s.Pets[m.Id].Home)continue;
   add(m.Y+Math.Min(45,m.Lift*1.5),()=>{
    Animal(m.Id,m.Frame,m.X,m.Y,m.Lift,m.Left);
    bool wool=m.Id==1&&s.Pets[1].Gifts>0;
    if(m.Sleeping||wool)Label(wool?"+ шерсть":"z Z",m.X-49,m.Y-m.Lift-102,98,16,Gold,true);
   });
  }
 }
 void ShowForestPet(int id,int x,int y){
  double time=animalClock;
  if(id==2){
   double part=time%5.8;
   double air=AnimalMotion.Clamp(Math.Min(part,3.8-part)/.56);
   int frame=air>0?AnimalMotion.Beat(2,time):6;
   Animal(2,frame,x+air*26*Math.Sin(part*1.65),y,air*(26+4*Math.Sin(time*8)),false);
  }else{
   double part=time%7.5;
   double u=AnimalMotion.Clamp(part/1.1)-AnimalMotion.Clamp((part-3.8)/1.1);
   bool walk=part<1.1||part>=3.8&&part<4.9;
   int pose=walk?(int)(time*8)%4:AnimalMotion.Sniff(part<3.8?part-1.1:part-4.9);
   Animal(3,pose,x+31-62*u,y,walk?2*Math.Abs(Math.Sin(time*12)):0,part<3.8);
  }
 }
 static readonly Point[] guests={new Point(449,497),new Point(540,480),
  new Point(909,399),new Point(806,501),new Point(999,475),new Point(490,365),new Point(863,330)};
 bool FestivalLive(){return s.Realm==5&&s.Festival==(int)(s.Clock/24);}
 void FestivalGuest(int id,int x,int y){
  double phase=animalClock%3.8;
  if(id==0)Animal(0,AnimalMotion.Wash(phase),x,y,0,false,.9);
  else if(id<3)Animal(id,AnimalMotion.Beat(id,animalClock),x,y,16+6*Math.Sin(animalClock*4+id),true,.9);
  else if(id==3)Animal(3,AnimalMotion.Sniff(phase),x,y,0,true,.9);
  else Sprite(26+id,x,y+Math.Sin(t*2+id)*7,74,id==5);
 }
}
