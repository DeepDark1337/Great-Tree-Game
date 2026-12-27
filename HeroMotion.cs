using System;
using System.Drawing;

// A gesture illustrates a completed transaction. Interrupting one never edits inventory.
enum Gesture { None, Plant, Pour, Gather, Offer, Reach }
sealed class HeroMotion {
 public Gesture Action;
 public double Time,Distance,Idle;
 public Point Focus;
 public int Pet=-1;
 public bool Left,Walking;
 int vertical;
 public void Start(Gesture gesture,Point p,double playerX,int pet=-1){
  Action=gesture;Focus=p;Pet=pet;Idle=Time=Distance=0;Walking=false;
  vertical=0;if(Math.Abs(p.X-playerX)>1)Left=p.X<playerX;
 }
 public void Stop(){
  Action=Gesture.None;Pet=-1;Time=Idle=0;
 }
 public void Tick(double dt,double dx,double dy){
  double moved=Math.Sqrt(dx*dx+dy*dy);
  Walking=moved>.001;
  if(Walking){
   Stop();Distance=(Distance+moved)%126;
   vertical=Math.Abs(dy)>Math.Abs(dx)*1.45?Math.Sign(dy):0;
   if(vertical==0)Left=dx<0;
   return;
  }
  Distance=0;
  if(Action==Gesture.None){Idle+=dt;return;}
  Time+=dt;
  double length=Action==Gesture.Pour?1.05:Action==Gesture.Gather?1.16:Action==Gesture.Offer?1.3:.78;
  if(Time>=length)Stop();
 }
 static readonly int[,] stride={{9,10,11,8},{4,5,6,7},{13,12,14,12}};
 public int Pose{
  get{
   if(Walking)return stride[vertical+1,(int)(Distance/31.5)];
   double t=Time;
   switch(Action){
    case Gesture.Pour:return t<.12||t>=.94?16:t<.23||t>=.84?17:t<.33||t>=.73?18:19;
    case Gesture.Plant:return t<.11||t>=.68?2:t<.23||t>=.55?3:20;
    case Gesture.Gather:return t<.09?2:t<.2?3:t<.37?20:t<.55?21:22;
    case Gesture.Offer:return t<.12||t>=1.18?2:t<.23||t>=1.05?3:23;
    case Gesture.Reach:return t<.12||t>.66?2:3;
   }
   if(vertical!=0)return vertical<0?8:12;
   return Idle%4.7>4.53?1:0;
  }
 }
 public bool Mirror{get{return vertical==0&&Left;}}
 public double Lift{get{return Walking?3.5*Math.Pow(Math.Sin(Distance*Math.PI/63),2):0;}}
}
