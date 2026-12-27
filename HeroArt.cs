using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

partial class Game {
 readonly HeroMotion hero=new HeroMotion();
 readonly Bitmap[] heroFrames=new Bitmap[24];
 // Absolute pivots at ground level, measured on the original 1536 by 1024 sheets.
 static readonly int[] bootX={224,585,934,1288,220,580,951,1327,
  197,579,956,1340,198,582,956,1340,219,570,910,1260,194,576,932,1282};
 static readonly int[] bootY={459,459,459,459,964,964,964,964,
  483,483,483,483,999,999,999,999,441,441,440,440,953,953,955,957};
 // Lift the midtones once when loading. Fully transparent edges, ink and white
 // highlights stay intact, and drawing a frame needs no extra lighting pass.
 static void LiftMidtones(Bitmap frame,int peak){
  var area=new Rectangle(0,0,frame.Width,frame.Height);
  var data=frame.LockBits(area,ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
  try{
   var lut=new byte[256];
   for(int i=0;i<256;i++){
    double x=i/255.0;
    lut[i]=(byte)Math.Round(i+peak*16*x*x*(1-x)*(1-x));
   }
   var row=new byte[frame.Width*4];
   for(int y=0;y<frame.Height;y++){
    var start=IntPtr.Add(data.Scan0,y*data.Stride);
    System.Runtime.InteropServices.Marshal.Copy(start,row,0,row.Length);
    for(int k=0;k<row.Length;k+=4){
     if(row[k+3]==0)continue;
     row[k]=lut[row[k]];row[k+1]=lut[row[k+1]];row[k+2]=lut[row[k+2]];
    }
    System.Runtime.InteropServices.Marshal.Copy(row,0,start,row.Length);
   }
  }finally{frame.UnlockBits(data);}
 }
 void LoadHero(){
  string[] names={"stride","direction","tools"};
  for(int sheet=0;sheet<3;sheet++)using(var source=Read(names[sheet])){
   int split=sheet==2?467:506;
   for(int k=0;k<8;k++){
    int i=sheet*8+k,x=k%4*384,y=k<4?0:split,h=k<4?split:1024-split;
    float scale=228f/(i<8?432:i<16?467:i<20?420:i==22?467:448);
    var tile=heroFrames[i]=new Bitmap(256,248,PixelFormat.Format32bppPArgb);
    using(var dc=Graphics.FromImage(tile)){
     dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
     dc.PixelOffsetMode=PixelOffsetMode.HighQuality;
     var dest=new RectangleF(128+(x-bootX[i])*scale,238+(y-bootY[i])*scale,384*scale,h*scale);
     dc.DrawImage(source,dest,new RectangleF(x,y,384,h),GraphicsUnit.Pixel);
    }
    LiftMidtones(tile,17);
   }
  }
  Disposed+=(sender,args)=>{foreach(var frame in heroFrames)frame.Dispose();};
 }
 void DrawHero(){
  int pose=hero.Pose;
  Shadow(s.X,s.Y,60-hero.Lift);
  var saved=g.Save();
  g.TranslateTransform((float)s.X,(float)(s.Y-hero.Lift));
  float breath=hero.Action==Gesture.None&&!hero.Walking?(float)Math.Sin(hero.Idle*2.6)*.006f:0;
  g.ScaleTransform(hero.Mirror?-.5f:.5f,.5f+breath);
  g.DrawImage(heroFrames[pose],-128,-238,256,248);
  g.Restore(saved);
  TrailLight(pose);
  if(pose==19)WaterStream();
  if(hero.Action==Gesture.Plant&&hero.Time>=.25&&hero.Time<.51){
   double u=(hero.Time-.25)/.26;
   double hand=s.X+(hero.Left?-31:31);
   double x=hand+(hero.Focus.X-hand)*u,y=s.Y-2+(hero.Focus.Y-s.Y)*u-10*Math.Sin(Math.PI*u);
   Line(0x653519,x,y,x+2,y-2,5);Line(0xffdb82,x,y,x+2,y-2,3);
  }
 }
 void WaterStream(){
  // Quadratic arc from the tilted spout, with moving highlights and a receding tail.
  double x=s.X+(hero.Left?-34:34),y=s.Y-30;
  double tx=hero.Focus.X,ty=hero.Focus.Y-3;
  double start=Math.Max(0,(hero.Time-.60)/.13),end=Math.Min(1,(hero.Time-.33)/.13);
  double px=0,py=0;
  for(int j=0;j<=12;j++){
   double u=start+(end-start)*j/12;
   double nx=x+(tx-x)*u,ny=y+(ty-y)*u-28*u*(1-u);
   if(j>0){
    Line(0x419ad1,px,py,nx,ny,4,172);
    Line(0xc5faff,px,py,nx,ny,2,((u-hero.Time*4+10)%1)<.25?254:166);
   }
   px=nx;py=ny;
  }
  if(end>=1)for(int j=-1;j<=1;j++){
   double u=(hero.Time*6+j*.27)%1;
   Line(0xa6eeff,tx+j*12*u,ty-22*u*(1-u),tx+j*(12*u+1),ty-22*u*(1-u)-2,2,195);
  }
 }
}
