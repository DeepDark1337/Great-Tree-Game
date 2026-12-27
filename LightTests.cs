using System;
using System.IO;
using System.Drawing;
partial class Game {
 void CheckLandmarks(){
  for(int i=0;i<8;i++){
   Point p=Island.Farm[i];
   Check(Island.Pick(p.X,p.Y)==i&&!Island.Free(p.X,p.Y),"bed centre "+i);
  }
  for(int i=0;i<8;i++){
   Point p=Island.Farm[i];
   foreach(var corner in rims[i])
    Check(Island.Pick((int)Math.Round(corner.X),(int)Math.Round(corner.Y))==i,"frame corner "+i);
   Check(Island.Free(p.X,524)&&Island.Pick(p.X,524)<0,"open aisle "+i);
   Check(plots[i,0].GetPixel(160,84).GetBrightness()>plots[i,1].GetPixel(160,84).GetBrightness(),"projected wet soil "+i);
   for(int side=0;side<=1;side++){
    var near=rims[i][3-side];var far=rims[i][side];
    double intercept=near.X+(far.X-near.X)*(-412-near.Y)/(far.Y-near.Y);
    Check(Math.Abs(intercept-851)<.01,"shared vanishing point "+i+" side "+side);
   }
  }
  var prior=new Save{X=650,Y=478};
  BedsView.RestorePosition(prior);
  Check(Island.Free(prior.X,prior.Y)&&prior.X==650&&Math.Abs(prior.Y-478)<32,"old farm position");
  var woods=new Save{X=650,Y=478,Forest=true,Realm=1};
  BedsView.RestorePosition(woods);
  Check(woods.X==650&&woods.Y==478,"other realm position");
  Check(contact.GetPixel(48,18).A<=64&&contact.GetPixel(48,18).A>contact.GetPixel(30,18).A&&contact.GetPixel(0,18).A==0,"feathered contact");
  Check(!Island.Free(392,469)&&Island.Free(407,547),"pen and path");
  Check(a[Soil].GetPixel(190,90).GetBrightness()>a[DampSoil].GetPixel(190,90).GetBrightness(),"wet soil shading");
  Check(a[Lantern].GetPixel(92,212).A>80,"lantern texture");
 }
 void CheckNightViews(){
  double clock=s.Clock;var previous=ClientSize;
  s.Clock=22;
  foreach(var size in sizes){
   ClientSize=size;
   using(var frame=new Bitmap(size.Width,size.Height)){
    using(var dc=Graphics.FromImage(frame)){
     OnPaint(new System.Windows.Forms.PaintEventArgs(dc,ClientRectangle));
    }
    int x=(int)(s.X*size.Width/1440),y=(int)((s.Y-52)*size.Height/810);
    Check(frame.GetPixel(x,y).A==255&&frame.GetPixel(x,y).GetBrightness()>.045,
      "night hero on map "+s.Realm+" at "+size.Width);
    if(size.Width==1280)frame.Save(s.Realm>1?"night"+s.Realm+".png":s.Forest?"woodsNight.png":"homeNight.png",System.Drawing.Imaging.ImageFormat.Png);
   }
  }
  s.Clock=clock;ClientSize=previous;
 }
 void CheckLight(){
  Directory.CreateDirectory("visual");
  page="";s.Intro=false;s.Clock=12;ClientSize=new Size(1280,720);
  Snap("visual/farm");s.Clock=22;Snap("visual/moon");
  s.Stage=6;s.Realm=1;s.Forest=true;s.X=391;s.Y=371;s.Clock=12;
  Snap("visual/grove");
  s.Met=true;s.Sequence=1;Snap("visual/riddle");
  s.Song=true;s.Reward=true;s.Root=true;s.Clock=22;Snap("visual/evening");
  s.Clock=12;Snap("visual/restored");
 }
}
