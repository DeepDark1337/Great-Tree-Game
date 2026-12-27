using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
partial class Game {
 Bitmap forest;
 int placing=-1;
 int CropIcon(int k){return k==11?36:k>=8?33+k-8:k<5?9+k:24+k-5;}
 void LoadExpansion(){LoadRealms();
 using(var img=Read("woods"))forest=Woodland(img);
 using(var sheet=Read("extras")){
 float f=sheet.Width/540f;
 int[][] rects={new[]{5,1,171,170},new[]{191,12,157,160},new[]{357,2,179,172},
 new[]{25,197,130,128},new[]{184,200,162,131},new[]{382,179,137,175},
 new[]{9,371,159,151},new[]{189,356,160,174},new[]{359,361,176,168}};
 for(int i=0;i<9;i++){
 var r=rects[i];int w=(int)(r[2]*f),h=(int)(r[3]*f);a[18+i]=new Bitmap(w,h);
 using(var gr=Graphics.FromImage(a[18+i]))using(var attr=new ImageAttributes()){
 var matrix=new ColorMatrix();matrix.Matrix33=1.35f;matrix.Matrix43=-.35f;
 attr.SetColorMatrix(matrix);
 gr.DrawImage(sheet,new Rectangle(0,0,w,h),(int)(r[0]*f),(int)(r[1]*f),w,h,GraphicsUnit.Pixel,attr);}
 }
 LiftMidtones(a[23],21); // Neva at the apothecary
 }}
 void Travel(bool enter){
 hero.Stop();Menu("");s.Forest=enter;s.Realm=enter?1:0;s.X=enter?391:1010;s.Y=enter?371:401;
 Say(enter?"Грибной лес    •    Западная арка ведёт домой":"Ласточкина высота");SaveNow();
 }
 void ForestAct(int i){
 if(i==0){Travel(false);return;}
 if(i>=8){Nursery(i);SaveNow();return;}
 if(i==1){ttl=0;if(!s.Met){s.Met=true;s.Fern=1;}Menu("fern");}
 else if(i<5)Say(Expansion.Ring(s,i-2));
 else if(i==5){
 if(s.Clock<s.NextSpores&&s.Spore>0)Say("Споры ещё созревают. Загляни через час");
 else{hero.Start(Gesture.Reach,Island.Woods[i],s.X);s.NextSpores=s.Clock+1;s.Spore+=3;s.Bag.Seeds[5]++;Say("Лесные споры +3   •   Сонный гриб +1");}
 }else{
 int k=i-4;var p=s.Pets[k];
 if(p.Home&&p.Joy>85)Say(Book.Pets[k]+" уже сыт"+(k==3?"а":""));
 else if(s.Spore==0)Say("Собери споры на юго-востоке");
 else{hero.Start(Gesture.Reach,Island.Woods[i],s.X,k);s.Spore--;p.Joy=100;p.Home=true;Say(Book.Pets[k]+"   •   "+Book.Habits[k]);}
 }
 SaveNow();
 }
 void PlaceAt(Point p){
 for(int i=0;i<4;i++){
 var lot=Expansion.Lots[i];
 if(Math.Abs(p.X-lot.X)<78&&Math.Abs(p.Y-lot.Y+41)<68){
 Say(Expansion.Place(s,placing,i));placing=-1;SaveNow();return;}
 }
 }
 void Buildings(Action<double,Action> add){
 for(int j=0;j<4;j++){int id=j;if(s.Sites[j]<0)continue;var p=Expansion.Lots[s.Sites[j]];
 add(p.Y,()=>{Grounded(Expansion.Icons[id],p.X,p.Y,id==0?152:id==1?131:id==2?109:75);
 if(id==2){for(int k=0;k<4;k++)Oval(0xa5ffff,p.X+Math.Sin(t*2+k)*25,p.Y-37-((t+k*.25)%1)*45,3,5);}

 });}
 }
 void Placement(){
 for(int i=0;i<4;i++){var p=Expansion.Lots[i];bool used=s.Sites.Contains(i);
 Panel(p.X-75,p.Y-94,150,105,18,Ink,used?Trim:Mint,194);
 if(!used)Sprite(Expansion.Icons[placing],p.X,p.Y-21,68);
 Label(used?"Занято":i%2==0?"Запад":"Восток",p.X-75,p.Y-19,150,16,used?Gold:Mint,true);}
 Panel(385,682,670,64);Label("Выбери свободную площадку    •    Esc отменяет перенос",385,682,670,19,White,true,64);
 }
 bool ForestFocus(int i){
  return hover>=0?hover==i:Island.Nearest(s.X,s.Y)==i;
 }
 bool Resonates(int i){
  return s.Song||(i==3&&s.Sequence>0)||(i==4&&s.Sequence>1);
 }
 static readonly int[] gillLight={0xf0ac7e,0xb4d4ed,0xf4d996};
 // Restore a little detail under the window glare. Fade out this pass when
 // the traveller is close enough to illuminate (or stand in front of) Neva.
 void NevaAtDusk(double night,int height){
  Point p=Island.Woods[1];
  double clearance=Math.Max(Math.Abs(s.X-p.X)-106,Math.Abs(s.Y-p.Y)-136);
  float opacity=(float)(.24*night*Math.Min(1,clearance/54));
  if(opacity<=0)return;
  var image=Miniature(23,(int)(height*1.35));
  int w=height*a[23].Width/a[23].Height;
  using(var attr=new ImageAttributes()){
   attr.SetColorMatrix(new ColorMatrix{Matrix33=opacity});
   g.DrawImage(image,new Rectangle(p.X-w/2,p.Y-height,w,height),
    0,0,image.Width,image.Height,GraphicsUnit.Pixel,attr);
  }
 }
 void ForestScene(){
  double night=1-s.Sun;
  g.DrawImage(forest,0,0,1440,810);
  using(var shade=new SolidBrush(RGB(0x20273d,s.Song?12:37)))g.FillRectangle(shade,0,0,1440,810);
  ForestGarden();
  for(int j=0;j<7;j++){double x=1242+Math.Sin(j*17)*17,y=409+(j*43+t*140)%106;Line(0xc9dfe8,x,y,x-4,y+14,2,46);}
  int[] h={186,132,78,79,71,s.NextSpores>s.Clock?24:49,70,70};
  bool drawn=false;
  foreach(int i in Enumerable.Range(0,8).OrderBy(k=>Island.Woods[k].Y)){
   var p=Island.Woods[i];int x=p.X,y=p.Y;
   if(!drawn&&s.Y<y){DrawHero();drawn=true;}
   if(i>=6){ShowForestPet(i-4,x,y);continue;}
   if(i==1)Shadow(x,y,54);
   if(i>=2&&i<=4&&Resonates(i))Glow(x,y-26,65,gillLight[i-2],60);
   if(i==1)Sprite(23,x,y,h[i]);else Grounded(i==0?2:FireCap+i-2,x,y,h[i]);
  }
  if(!drawn)DrawHero();
  Dusk(night*.93);
  Glow(245,254,64,0xa99ce3,72);
  if(night>.02){
   foreach(var p in new[]{new Point(795,45),new Point(329,107),new Point(76,190),new Point(804,195)})
    Glow(p.X,p.Y,92,0xffbb60,(int)(night*103));
   Glow(814,183,43,0xffbf6a,(int)(night*76));
   NevaAtDusk(night,h[1]);
  }
  ForestVisitors();
  for(int i=1;i<=7;i++){
   var p=Island.Woods[i];int x=p.X,y=p.Y;
   bool clue=i>=2&&i<=4;
   if(clue){
    bool lit=Resonates(i);
    Glow(x,y-33,37,gillLight[i-2],(int)((lit?52:14)+night*54));
    if(lit&&!s.Song)Label("♫",x-20,y-111+Math.Sin(t*3)*3,40,22,Gold,true);
   }
   if(ForestFocus(i)||clue&&s.Met&&!s.Song||i==1&&!s.Met||i==5&&s.Met&&s.Spore==0&&!s.Root){
    string str=i==1?"Нева":i==5?"Споры":clue?Island.ForestLabels[i]:Book.Pets[i-4];
    NamePlate(str,x,y+4,clue&&Resonates(i)?Gold:0xe9d2b1);
   }
  }
  for(int i=8;i<=10;i++)if(ForestFocus(i)||s.Reward&&!s.Root&&i==(s.Bottle?9:8)||i==10&&s.Root&&s.NextBloom==0){
   var p=Island.Spots[i];
   NamePlate(i==8?"Родник":i==9?"Питомник":"Пасека",p.X,p.Y+1,0xe9d2b1);
  }
  if(path.Count>0){var p=path.Last();Oval(Gold,p.X,p.Y,22,11);}
 }
}
