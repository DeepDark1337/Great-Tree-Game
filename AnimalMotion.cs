using System;
using System.Drawing;

// Positions are ground contacts. The vertical offset only affects the body,
// never the shadow, route, or ordering against the fence.
sealed class AnimalMotion {
 public readonly int Id;
 public double X,Y,Lift;
 public int Frame;
 public bool Left,Sleeping;
 int stop;
 double elapsed,fromX,fromY,duration;
 bool travelling;
 readonly Point[] path;
 static readonly Point[][] Paths={
  new[]{new Point(320,477),new Point(397,473),new Point(406,551),new Point(510,572),new Point(403,558),new Point(397,473)},
  new[]{new Point(490,468),new Point(444,448),new Point(610,383),new Point(827,400),new Point(621,427),new Point(457,471)},
  new[]{new Point(861,385),new Point(1014,373),new Point(815,398),new Point(688,368)},
  new[]{new Point(279,551),new Point(374,569),new Point(478,604),new Point(414,581),new Point(316,556)}
 };
 public AnimalMotion(int id){
  Id=id;path=Paths[id];X=path[0].X;Y=path[0].Y;
  Left=id==1;duration=new[]{.6,1.3,.3,1.1}[id];Frame=id==0?0:6;
 }
 public static double Clamp(double x){return Math.Max(0,Math.Min(1,x));}
 static double Ease(double x){x=Clamp(x);return x*x*(3-2*x);}
 public static int Wash(double time){
  if(time<.27||time>=2.02)return 0;
  if(time<.52||time>1.82)return 5;
  return ((int)((time-.52)/.22)%2==0)?6:7;
 }
 public static int Beat(int id,double time){
  return (int)(time*(id==1?8:11))%6;
 }
 public static int Sniff(double time){
  if(time<.35)return 4;
  if(time>1.8)return 6;
  return (time-.35)%.72<.52?5:4;
 }
 static int Hop(double part){
  if(part<.16)return 1;
  if(part<.32)return 2;
  if(part<.63)return 3;
  if(part<.79)return 4;
  return part<.91?1:0;
 }
 void Depart(bool home){
  fromX=X;fromY=Y;
  stop=(stop+1)%(home?path.Length:2);
  double dx=path[stop].X-X,dy=path[stop].Y-Y;
  Left=dx<0;
  double span=Math.Sqrt(dx*dx+dy*dy);
  if(Id==0)duration=Math.Max(1,Math.Round(span/46))*.76;
  else if(Id==3)duration=span/86;
  else duration=1.05+span/(Id==1?91:123);
  travelling=true;
 }
 void Arrive(){
  X=path[stop].X;Y=path[stop].Y;
  Lift=0;travelling=false;
  duration=Id==0?(stop%2==1?2.54:1.04):Id==3?2.65:1.23;
 }
 public void Tick(double dt,bool home,bool dark){
  if(!travelling&&dark&&Id!=0){
   Sleeping=true;Frame=7;Lift=0;return;
  }
  Sleeping=false;
  elapsed+=dt;
  while(elapsed>=duration){
   elapsed-=duration;
   if(travelling)Arrive();else Depart(home);
  }
  if(!travelling){
   Frame=Id==0?(duration>2?Wash(elapsed):0):Id==3?Sniff(elapsed):6;
   return;
  }
  double u=elapsed/duration,p=u;
  if(Id==0){
   int jumps=(int)Math.Round(duration/.76);
   double jump=u*jumps,part=jump-Math.Floor(jump);
   double air=Clamp((part-.16)/.63);
   p=(Math.Floor(jump)+air)/jumps;
   Lift=4*air*(1-air)*23;
   Frame=Hop(part);
  }else if(Id==3){
   // Stride frequency follows distance instead of wall time.
   double stride=elapsed*86/39;
   Frame=(int)(stride*4)%4;
   Lift=2.4*Math.Pow(Math.Sin(stride*2*Math.PI),2);
  }else{
   p=Ease(u);
   double rise=Ease(Math.Min(elapsed,duration-elapsed)/.43);
   Lift=rise*((Id==1?28:39)+4*Math.Sin(elapsed*8));
   Frame=Beat(Id,elapsed);
  }
  X=fromX+(path[stop].X-fromX)*p;
  Y=fromY+(path[stop].Y-fromY)*p;
 }
}
