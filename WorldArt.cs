using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
partial class Game{
 Bitmap[] worlds=new Bitmap[6];
 void LoadRealms(){
 LoadRealmDetails();
 for(int k=2;k<=5;k++)using(var src=Read(new[]{"","","winter","sky","town","festival"}[k]))worlds[k]=RealmPalette(src,k);
 a[36]=Read("tree");
 using(var src=Read("relics")){
 float f=src.Width/540f;
 int[][] cells={new[]{23,1,137,177},new[]{192,0,137,178},new[]{389,0,129,178},new[]{10,182,151,163},new[]{179,181,183,164},new[]{365,181,169,167},new[]{0,350,177,181},new[]{180,350,177,173},new[]{364,350,176,176}};
 for(int i=0;i<9;i++){
 var b=cells[i];a[27+i]=src.Clone(new Rectangle((int)(b[0]*f),(int)(b[1]*f),(int)(b[2]*f),(int)(b[3]*f)),PixelFormat.Format32bppPArgb);}
 }}
 void NamePlate(string name,int x,int y,int color=Gold){
 int w=Math.Max(78,name.Length*9+19);Panel(x-w/2,y,w,28,13,Ink,color,221);Label(name,x-w/2,y,w,15,color,true,28);
 }
 void ForestGarden(){
 for(int i=0;i<5;i++){
 double x=1057+Math.Cos(i*62+t)*77,y=557+Math.Sin(i*17+t)*24;
 Oval(0xb3f8ff,x,y,23,3,135);}
 if(s.Root){
  Sprite(FireCap+3,353,523,40);
  Sprite(FireCap+1,432,562,45);
  Sprite(FireCap+3,497,594,39);
 }
 if(s.Reward&&!s.Root){var p=Island.Spots[s.Bottle?9:8];Glow(p.X,p.Y-13,42,0xffebb2,72);}
 }
 void RealmGarden(int r){
  if(r==2&&s.Thaw){
   for(int j=0;j<7;j++)Sprite(33,387+j*105,562+Math.Cos(j*16)*21,31+j%3*8);
  }
  if(r==3&&s.Air){
   for(int j=0;j<6;j++)Sprite(34,562+j*52,472+Math.Sin(j*21)*16,29+j%3*8);
   Fly(0,420,244,145,30,58,1.2);
  }
  if(r==4){
   if(s.Glow){
    Sprite(35,401,501,47);Sprite(35,433,520,36,true);
    Sprite(35,668,564,39);Sprite(35,755,575,51,true);
    Sprite(35,1009,511,46,true);Sprite(35,1038,498,34);
   }
   if(s.Keeper){Glow(720,232,237,Mint,89);Sprite(36,720,372,512);Fly(2,740,240,150,38,33,1.3);}
  }
  if(FestivalLive())Fly(1,582,201,81,31,34,2.4);
 }
 void Landmark(int r,int i,int x,int y){
  if(r==2&&i>0&&i<4){Hearth(i,x,y);return;}
  if(r==5&&i==4)return;
  Shadow(x,y,r==4&&i<4&&i!=0?42:76);
  if(i==0){Sprite(2,x,y,r==3?109:143);return;}
  switch(r){
   case 2:Sprite(30,x,y+Math.Sin(t)*3,91);break;
   case 3:
    if(i==2)HighWind(x,y);
    else if(i==4)Sprite(31,x,y-7+Math.Sin(t*2)*8,82);
    else Sprite(i==1?Postbox:Bell,x,y,i==1?81:98);
    break;
   case 4:
    if(i==4)Sprite(32,x,y+Math.Sin(t*3)*7,100);
    else Sprite((s.Lights&(1<<(i-1)))!=0?Alight:Unlit,x,y,104);
    break;
   case 5:Sprite(i==1?29:i==2?17:23,x,y,i==2?72:112);break;
  }
 }
 void RealmHints(int r){
  for(int i=0;i<5;i++){
   var p=Island.Spots[i];
   bool focus=hover==i||target==i;
   if(r==2&&i>=1&&i<=3&&!s.Thaw){
    int v=s.Fires[i-1],need=Atlas.Heat[i-1];
    NamePlate(new string('✦',need)+"   "+v,p.X,p.Y-133,v==need?Mint:Gold);
   }
   if(r==3&&i==2&&(focus||!s.Air)){
    NamePlate(s.Wind==0?"← Запад":"Восток →",p.X,p.Y+4);continue;
   }
   if(focus||r==3&&!s.Air&&Island.Dist(s.X,s.Y,p)>112&&(s.Mail==0&&i==1||s.Mail==1&&s.Wind==1&&i==3||s.Mail==2&&s.Wind==0&&i==1)
     ||r==5&&i==2&&s.Festival!=(int)(s.Clock/24))
    NamePlate(Atlas.Labels[r][i],p.X,p.Y+9);
  }
 }
 void RealmScene(){
  int r=s.Realm;double night=1-s.Sun;
  g.DrawImage(worlds[r],0,0,1440,810);
  RealmGarden(r);
  bool drawn=false;
  int count=FestivalLive()?5+guests.Length:5;
  foreach(int i in Enumerable.Range(0,count).OrderBy(k=>k<5?Island.Spots[k].Y:guests[k-5].Y)){
   var p=i<5?Island.Spots[i]:guests[i-5];
   if(!drawn&&s.Y<p.Y){DrawHero();drawn=true;}
   if(i<5)Landmark(r,i,p.X,p.Y);
   else FestivalGuest(i-5,p.X,p.Y);
  }
  if(!drawn)DrawHero();
  Dusk(night*(r==5?.78:.93));
  RealmLights(r,night);
  RealmHints(r);
  if(path.Count>0){var p=path.Last();Oval(Gold,p.X,p.Y,22,11);}
 }
}
