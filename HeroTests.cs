using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Game {
 void CheckPetRoute(){
  // Move the bunny beyond the pen. Clicking it should route to its current position.
  var backup=motion[0];var pet=s.Pets[0];
  double x=s.X,y=s.Y;
  try{
   s.X=690;s.Y=595;s.Pets[0]=new Pet{Home=true,X=476,Y=575};
   motion[0]=new AnimalMotion(0){X=476,Y=575};
   Go(476,554);Check(target==11&&approach==0,"select roaming bunny");
   for(int i=0;i<100&&target>=0;i++)UpdateGame(.04);
   Check(target<0&&Island.Dist(s.X,s.Y,new Point(476,575))<=76&&hero.Action==Gesture.None,"approach pet without fruit");
  }finally{motion[0]=backup;s.Pets[0]=pet;s.X=x;s.Y=y;CancelRoute();hero.Tick(.1,0,0);}
 }
 void CheckHero(){
  var h=new HeroMotion();
  h.Tick(.1,-15,0);Check(h.Mirror&&h.Pose==4,"left stride");
  h.Tick(.1,0,-28);Check(!h.Mirror&&h.Pose==10,"back stride");
  h.Tick(.1,0,24);Check(h.Pose==14,"front stride");
  h.Tick(.1,0,0);Check(h.Pose==12&&h.Lift==0,"feet planted");
  h.Start(Gesture.Offer,new Point(45,99),90,0);
  h.Tick(.48,0,0);Check(h.Mirror&&h.Pose==23&&h.Pet==0,"face rabbit");
  h.Tick(.01,2,0);Check(h.Action==Gesture.None&&!h.Mirror&&h.Pet<0,"move cancels gesture");
  h.Start(Gesture.Gather,new Point(120,10),110);
  h.Tick(.72,0,0);Check(h.Pose==22,"basket raised");h.Tick(.6,0,0);
  Check(h.Pose==0,"release basket");
  foreach(var frame in heroFrames)if(frame==null||frame.GetPixel(128,175).A<20)throw new Exception("missing pose");
  Check(true,"24 transparent hero frames loaded");
 }
 // Optional fixed-step close-up of gameplay for reviewing contacts and tool timing.
 void HeroFrames(){
  Directory.CreateDirectory("hero");
  s.Clock=12;page="";s.Intro=false;s.X=557;s.Y=447;
  for(int i=0;i<94;i++){
   if(i==0)OnKeyDown(new KeyEventArgs(Keys.Right));
   if(i==9)OnKeyUp(new KeyEventArgs(Keys.Right));
   if(i==12){SelectSlot(2);Act(0);}
   if(i==28){SelectSlot(0);Act(0);}
   if(i==51)s.Beds[0].Age=100;
   if(i==61)Act(0);
   if(i==84)OnKeyDown(new KeyEventArgs(Keys.Left));
   using(var b=new Bitmap(512,332)){
    using(g=Graphics.FromImage(b)){
     g.SmoothingMode=SmoothingMode.AntiAlias;
     g.ScaleTransform(1.46f,1.46f);g.TranslateTransform(-487,-303);
     Scene();
    }
    b.Save("hero/"+i.ToString("D3")+".png",System.Drawing.Imaging.ImageFormat.Png);
   }
   UpdateGame(.06);
  }
  Check(s.Harvest==1,"harvest demo");
  OnKeyUp(new KeyEventArgs(Keys.Left));Visit(11);
  for(int n=0;n<8;n++)UpdateGame(.06);
  Snap("feeding");
 }
}
