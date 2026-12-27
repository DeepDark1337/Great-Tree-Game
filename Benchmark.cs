using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
partial class Game {
 // Optional --test --bench uses the actual game window, with a
 // fixed simulation step. RenderWindow measures CPU frame cost without timer waits.
 bool measuring;
 long sceneTicks,hudTicks,lightTicks,groundTicks;
 int paintCount;
 bool timingRun;
 int timingPhase,skip;
 double prevSample;
 readonly System.Collections.Generic.List<double> samples=new System.Collections.Generic.List<double>();
 void StartTiming(){
  SetupFarm();timingRun=true;showFps=true;
  BeginPhase();StartFrames();
 }
 void BeginPhase(){
  samples.Clear();skip=18;
  ClientSize=sizes[timingPhase<2?0:3];
  s.Clock=timingPhase==4?17.95:timingPhase==1||timingPhase==3||timingPhase==6?22:12;
  bool woods=timingPhase>=5;s.Forest=woods;s.Realm=woods?1:0;
  s.X=705;s.Y=woods?323:420;down.Clear();down.Add(Keys.Right);
 }
 void RecordFrame(){
  double now=watch.Elapsed.TotalMilliseconds;
  if(skip>0)skip--;
  else samples.Add(now-prevSample);
  prevSample=now;
  if(samples.Count%24==0&&skip==0){
   bool right=down.Contains(Keys.Right);
   down.Clear();down.Add(right?Keys.Left:Keys.Right);
  }
  if(samples.Count<180)return;
  samples.Sort();
  File.AppendAllText("checks.txt",string.Format(CultureInfo.InvariantCulture,
   "{0} {1} {2:F1} fps, p95 interval {3:F2} ms, frames >33.4ms {4}/{5}\r\n",
   ClientSize.Width,timingPhase==5?"forest-day":timingPhase==6?"forest-night":timingPhase==4?"sunset":timingPhase%2==0?"day":"night",1000/samples.Average(),samples[170],samples.Count(v=>v>33.4),samples.Count));
  Snap("timing"+timingPhase);
  if(++timingPhase<7)BeginPhase();
  else{
   timingRun=false;StopFrames();File.AppendAllText("checks.txt","PASS");
   BeginInvoke(new Action(Close));
  }
 }
 void SetupFarm(){
  page="";s.Intro=false;s.Stage=6;s.Sites=new[]{1,0,2,3};s.Flowers=12;
  for(int j=0;j<8;j++)s.Beds[j]=new Bed{Kind=j%5,Water=true,Age=100};
  foreach(var pet in s.Pets)pet.Home=true;
  s.Clock=12;Garden.Tick(s,10);s.Clock=12;
 }
 void Benchmark(){
  SetupFarm();
  bool quick=Environment.GetCommandLineArgs().Contains("--quick");
  foreach(int size in quick?new[]{0}:new[]{0,3}){
   ClientSize=sizes[size];
   foreach(int scene in quick?new[]{0,1,2}:new[]{0,1,2,3,4,5,6}){
    s.Realm=Math.Max(0,scene-1);s.Forest=s.Realm>0;s.Clock=scene==0?12:22;
    s.Keeper=scene==6;s.Festival=0;
    var start=s.Forest?Atlas.Spawn[s.Realm]:new Point(705,420);
    s.X=start.X;s.Y=start.Y;
    down.Add(Keys.Right);
    for(int k=0;k<4;k++){UpdateGame(1.0/60);RenderWindow();}
    Snap("bench"+scene+"-"+ClientSize.Width);
    measuring=true;paintCount=0;sceneTicks=hudTicks=groundTicks=lightTicks=0;
    long sim=0;int n=quick?12:30;
    var frames=new double[n];
    for(int k=0;k<n;k++){
     if(k==n/2){down.Clear();down.Add(Keys.Left);}
     long before=Stopwatch.GetTimestamp();
     UpdateGame(1.0/60);
     sim+=Stopwatch.GetTimestamp()-before;
     RenderWindow();
     frames[k]=(Stopwatch.GetTimestamp()-before)*1000.0/Stopwatch.Frequency;
    }
    measuring=false;down.Clear();
    if(paintCount!=n)throw new Exception("Expected window repaints "+n+" got "+paintCount);
    Array.Sort(frames);
    double ms=1000.0/n/Stopwatch.Frequency;
    File.AppendAllText("checks.txt",string.Format(CultureInfo.InvariantCulture,
     "{0} {1} {2:F2}ms p95={3:F2} sim={4:F3} scene={5:F2} base={6:F2} dusk={7:F2} hud={8:F2} present={9:F2}\r\n",
     ClientSize.Width,new[]{"FarmDay","FarmNight","Forest","Snow","Sky","Fairies","Festival"}[scene],
     frames.Average(),frames[(int)Math.Ceiling(.95*n)-1],sim*ms,sceneTicks*ms,groundTicks*ms,lightTicks*ms,hudTicks*ms,frames.Average()-(sceneTicks+hudTicks+sim)*ms));
   }
  }
  File.AppendAllText("checks.txt","PASS");
 }
}
