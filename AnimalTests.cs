using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;

partial class Game {
 void CheckMotion(){
  for(int id=0;id<4;id++){
   var m=new AnimalMotion(id);
   var poses=new HashSet<int>();
   bool still=true,arc=false,continuous=true,turn=false;
   for(int i=0;i<1800;i++){
    double x=m.X,y=m.Y;
    m.Tick(1.0/60,true,false);
    poses.Add(m.Frame);
    double d=Math.Sqrt(Math.Pow(m.X-x,2)+Math.Pow(m.Y-y,2));
    if(id==0&&m.Frame>=5&&d>.001)still=false;
    if(d>4||m.Lift<0)continuous=false;
    if(m.Lift>18)arc=true;
    if(m.Left)turn=true;
   }
   Check(continuous&&turn,"route and reversal "+id);
   if(id==0)Check(still&&poses.Count==8&&arc,"jump, grounded grooming and eight poses");
   if(id==1||id==2)Check(arc&&poses.Count==7,"wingbeats and landing "+id);
   if(id==3)Check(poses.Count==7,"fox strides and sniff");
   for(int j=0;j<320;j++)m.Tick(.02,true,true);
   if(id!=0)Check(m.Sleeping&&m.Lift==0&&m.Frame==7,"rest after landing "+id);
  }
  var rabbit=new AnimalMotion(0);
  bool enclosed=true;
  for(int i=0;i<300;i++){rabbit.Tick(.1,false,false);if(rabbit.Y>500||rabbit.X>405)enclosed=false;}
  Check(enclosed,"rabbit stays in pen before taming");
 }
 // Optional close-ups from the real game renderer. Never capture the desktop.
 void PenFrames(){
  Directory.CreateDirectory("pen");
  s.Clock=12;page="";s.Intro=false;
  for(int i=0;i<102;i++){
   using(var b=new Bitmap(534,312)){
    using(g=Graphics.FromImage(b)){
     g.SmoothingMode=SmoothingMode.AntiAlias;
     g.ScaleTransform(1.5f,1.5f);g.TranslateTransform(-229,-326);
     Scene();
    }
    b.Save("pen/"+i.ToString("D3")+".png",System.Drawing.Imaging.ImageFormat.Png);
   }
   UpdateGame(.06);
  }
 }
}
