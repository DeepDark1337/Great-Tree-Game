using System;
using System.IO;
using System.Drawing;
partial class Game {
 void CheckLandmarks(){
  for(int i=0;i<8;i++){
   Point p=Island.Farm[i];
   Check(Island.Pick(p.X,p.Y)==i&&!Island.Free(p.X,p.Y),"bed centre "+i);
  }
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
