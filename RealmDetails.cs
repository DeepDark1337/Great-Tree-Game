using System;
using System.Drawing;
using System.Drawing.Imaging;

partial class Game {
 const int SnowRaft=52,Bell=53,Postbox=54,Unlit=55,Alight=56,Sock=57,Paper=58;
 // Grade the painted backgrounds once. Preserve luminance differences between
 // the blue ice, warm cloud banks, mauve woods and lantern garden.
 Bitmap RealmPalette(Bitmap src,int realm){
  float chroma,red,green,blue;
  switch(realm){
   case 2: chroma=.49f;red=.85f;green=.87f;blue=.92f;break;
   case 3: chroma=.58f;red=.91f;green=.87f;blue=.86f;break;
   case 4: chroma=.56f;red=.9f;green=.91f;blue=.93f;break;
   default:chroma=.55f;red=.89f;green=.85f;blue=.89f;break;
  }
  float k=1-chroma,r=.24f*k,g=.65f*k,b=.11f*k;
  return ToneScene(src,new ColorMatrix(new[]{
   new[]{red*(r+chroma),green*r,blue*r,0,0},
   new[]{red*g,green*(g+chroma),blue*g,0,0},
   new[]{red*b,green*b,blue*(b+chroma),0,0},
   new[]{0f,0f,0f,1f,0f},new[]{.029f,.032f,.05f,0,1f}}));
 }
 void LoadRealmDetails(){
  using(var src=Read("realmDetails")){
   Rectangle[] boxes={
    new Rectangle(4,103,410,253),new Rectangle(436,0,375,410),new Rectangle(877,0,345,402),
    new Rectangle(124,414,166,416),new Rectangle(541,413,168,417),new Rectangle(842,424,408,405),
    new Rectangle(95,841,224,409),new Rectangle(513,841,224,409),new Rectangle(931,841,225,409)};
   for(int i=0;i<boxes.Length;i++)a[SnowRaft+i]=src.Clone(boxes[i],PixelFormat.Format32bppPArgb);
  }
  Disposed+=(sender,args)=>{
   for(int id=SnowRaft;id<=Paper+2;id++)a[id].Dispose();
   for(int r=2;r<=5;r++)worlds[r].Dispose();
  };
 }
 void Decorate(){
  int color=new[]{0xffbc53,0x93d9ce,0xff99a3}[s.Garlands];
  if(s.Realm==5){
   // Two short runs from the stall roofs to the stage pillars.
   for(int side=-1;side<=1;side+=2){
    int x=720+side*178,y=119;
    for(int j=1;j<=6;j++){
     int nextX=x+side*46,nextY=119+15*j+(int)(Math.Sin(Math.PI*j/6)*53);
     Line(0x392c32,x,y,nextX,nextY,2,214);
     x=nextX;y=nextY;
     if(j<6)PaperLight(x,y,color);
    }
   }
  }else{
   int y=214;
   for(int j=0;j<=10;j++){
    int x=273+89*j,top=214+(int)(Math.Sin(Math.PI*j/10)*54);
    if(j>0)Line(0x392c32,x-89,y,x,top,2,214);
    y=top;
    if(j>0&&j<10)PaperLight(x,y,color);
   }
  }
 }
 void PaperLight(int x,int y,int color){
  Glow(x,y+17,42,color,(int)(57+75*(1-s.Sun)));
  Sprite(Paper+s.Garlands,x,y+44,46);
  Glow(x,y+17,14,color,(int)(48+90*(1-s.Sun)));
 }
 void Hearth(int i,int x,int y){
  int fire=s.Fires[i-1];
  Ground(SnowRaft,x,y+37,149,77);
  Detail(SnowRaft,x,y+37,149,77);
  Grounded(27,x,y,98);
  if(fire>0)Glow(x+6,y-30,25+fire*9,0xff982e,40+fire*20);
 }
 void HighWind(int x,int y){
  // Mirror the fabric around the pole, keeping the clickable foot anchored.
  int sign=s.Wind==1?1:-1;
  int width=(int)(87+Math.Sin(t*4)*4);
  Ground(Sock,x+sign*width*34/100,y,width,95,sign<0);
  Detail(Sock,x+sign*width*34/100,y,width,95,sign<0);
 }
 void RealmLights(int r,double night){
  var arch=Island.Spots[0];
  Glow(arch.X,arch.Y-(r==3?39:54),68,0xac97ed,(int)(68+night*55));
  if(r==2){
   for(int i=1;i<=3;i++){
    var p=Island.Spots[i];int v=s.Fires[i-1];
    if(v>0)Glow(p.X+7,p.Y-31,37+10*v,0xffab48,(int)(30+v*(17+22*night)+6*Math.Sin(t*4+i)));
    if(v==Atlas.Heat[i-1])Glow(p.X,p.Y+10,97,0xffbb5f,45);
   }
   if(night>.01)foreach(var p in new[]{new Point(307,168),new Point(392,136),new Point(126,265),new Point(393,591),new Point(1088,228),new Point(1325,320)})
    Glow(p.X,p.Y,72,0xffb565,(int)(night*144));
  }else if(r==3){
   if(!s.Air){
    var p=Island.Spots[s.Mail==1?3:1];
    Glow(p.X,p.Y-54,59,0xffd796,(int)(45+Math.Sin(t*2)*16+night*46));
   }
  }else if(r==4){
   for(int j=0;j<3;j++)if((s.Lights&(1<<j))!=0){
    var p=Island.Spots[j+1];
    Glow(p.X,p.Y-78,88,0xffb650,(int)(81+65*night));
    Glow(p.X,p.Y-78,21,0xffdf8d,142);
    Glow(p.X,p.Y,64,0xffc267,51);
    if(j!=1)Glow(j==0?160:1283,296,104,0xffbd68,(int)(77+night*43));
   }
   Glow(722,278,69,0xbbe8d6,(int)(32+night*71));
  }else{
   Decorate();
   foreach(var p in new[]{new Point(132,299),new Point(1350,297),new Point(300,595),new Point(1056,594),new Point(632,172)})
    Glow(p.X,p.Y,87,0xffad5c,(int)(41+night*85));
   Glow(926,533,21,Gold,128);Glow(926,533,5,0xffe6a3,240);
  }
 }
}
