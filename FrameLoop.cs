using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;

partial class Game {
 // A private waitable timer wakes the UI at the next deadline. Mouse and
 // keyboard messages interrupt the wait. No system timer resolution changes.
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]
 static extern IntPtr CreateWaitableTimerEx(IntPtr attr,string name,uint flags,uint access);
 [DllImport("kernel32.dll")]
 static extern bool SetWaitableTimer(IntPtr handle,ref long due,int period,IntPtr callback,IntPtr state,bool resume);
 [DllImport("user32.dll")]
 static extern uint MsgWaitForMultipleObjectsEx(uint count,IntPtr[] handles,uint timeout,uint mask,uint flags);
 [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr handle);
 const uint AllInput=0x04ff,InputAvailable=4;
 readonly IntPtr[] clockHandle=new IntPtr[1];
 double nextFrame,fpsSince;
 bool running,showFps;
 int frames;
 string fpsText="…";
 void StartFrames(){
  if(running)return;
  clockHandle[0]=CreateWaitableTimerEx(IntPtr.Zero,null,2,0x100002);
  running=true;last=nextFrame=watch.Elapsed.TotalSeconds;ResetFps();
  Application.Idle+=FrameIdle;
 }
 void ResetFps(){
  frames=0;fpsSince=watch.Elapsed.TotalSeconds;fpsText="…";
 }
 void StopFrames(){
  if(!running)return;
  running=false;
  Application.Idle-=FrameIdle;
  if(clockHandle[0]!=IntPtr.Zero)CloseHandle(clockHandle[0]);
  clockHandle[0]=IntPtr.Zero;
 }
 bool WaitFrame(double delay){
  if(delay<=0)return MsgWaitForMultipleObjectsEx(0,null,0,AllInput,InputAvailable)==258;
  long due=-(long)Math.Max(1,delay*10000000);
  if(clockHandle[0]!=IntPtr.Zero&&SetWaitableTimer(clockHandle[0],ref due,0,IntPtr.Zero,IntPtr.Zero,false))
   return MsgWaitForMultipleObjectsEx(1,clockHandle,250,AllInput,InputAvailable)==0;
  return MsgWaitForMultipleObjectsEx(0,null,(uint)Math.Ceiling(delay*1000),AllInput,InputAvailable)==258;
 }
 void FrameIdle(object sender,EventArgs args){
  while(running&&!IsDisposed&&IsHandleCreated){
   if(!WaitFrame(nextFrame-watch.Elapsed.TotalSeconds))return;
   double now=watch.Elapsed.TotalSeconds;
   if(WindowState==FormWindowState.Minimized||!Visible){
    nextFrame=now+.2;last=fpsSince=now;frames=0;continue;
   }
   double period=page==""?1.0/60:1.0/12;
   nextFrame=Math.Max(nextFrame+period,now);
   double dt=Math.Min(.1,now-last);last=now;
   UpdateGame(dt);
   if(IsDisposed||!IsHandleCreated)return;
   RenderWindow();
   if(page=="")frames++;
   if(page==""&&now-fpsSince>=.75){
    fpsText=(frames/(now-fpsSince)).ToString("F0")+" FPS";fpsSince=now;frames=0;
   }
   if(timingRun)RecordFrame();
  }
 }
 void RenderWindow(){
  using(var dc=CreateGraphics())using(var e=new PaintEventArgs(dc,ClientRectangle))OnPaint(e);
 }
}
