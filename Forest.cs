using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
partial class Game {
 Bitmap forest;
 int placing=-1;
 int CropIcon(int k){return k<5?9+k:24+k-5;}
 void LoadExpansion(){
 using(var img=Read("woods"))forest=new Bitmap(img,1440,810);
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
 }}
 void Travel(bool enter){
 Menu("");s.Forest=enter;s.X=enter?365:1010;s.Y=enter?465:401;
 Say(enter?"Грибной лес    •    Западная арка ведёт домой":"Ласточкина высота");SaveNow();
 }
 void ForestAct(int i){
 if(i==0){Travel(false);return;}
 if(i==1){ttl=0;if(!s.Met){s.Met=true;s.Fern=1;}Menu("fern");}
 else if(i<5)Say(Expansion.Ring(s,i-2));
 else if(i==5){
 if(s.Clock<s.NextSpores)Say("Споры ещё созревают. Загляни через час");
 else{s.NextSpores=s.Clock+1;s.Spore+=2;s.Bag.Seeds[5]++;Say("Лесные споры +2   •   Сонный гриб +1");}
 }else{
 int k=i-4;var p=s.Pets[k];
 if(p.Home&&p.Joy>85)Say(Book.Pets[k]+" уже сыт"+(k==3?"а":""));
 else if(s.Spore==0)Say("Собери споры на юго-востоке");
 else{s.Spore--;p.Joy=100;p.Home=true;Say(Book.Pets[k]+"   •   "+Book.Habits[k]);}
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
 add(p.Y,()=>{Shadow(p.X,p.Y,164);Sprite(Expansion.Icons[id],p.X,p.Y,id==0?152:id==1?131:id==2?109:75);
 if(id==2){for(int k=0;k<12;k++)Oval(0xa5ffff,p.X+Math.Sin(t*2+k)*25,p.Y-37-((t+k*.1)%1)*45,3,5);}
 if(id==3)for(int k=0;k<8;k++)Glow(p.X+Math.Cos(t+k)*65,p.Y-69+Math.Sin(t*2+k)*25,10,Gold,221);
 });}
 for(int i=2;i<4;i++){int k=i;if(!s.Pets[k].Home)continue;
 add(k==2?365:570,()=>{double x=(k==2?870:420)+75*Math.Sin(t*.6+k),y=(k==2?366:568)+6*Math.Sin(t*3);
 Shadow(x,y,51);Sprite(19+k,x,y-(k==2?20:0),63,Math.Cos(t*.6+k)<0);});}
 }
 void Placement(){
 for(int i=0;i<4;i++){var p=Expansion.Lots[i];bool used=s.Sites.Contains(i);
 Panel(p.X-75,p.Y-94,150,105,18,Ink,used?Trim:Mint,194);
 if(!used)Sprite(Expansion.Icons[placing],p.X,p.Y-21,68);
 Label(used?"Занято":i%2==0?"Запад":"Восток",p.X-75,p.Y-19,150,16,used?Gold:Mint,true);}
 Panel(385,682,670,64);Label("Выбери свободную площадку    •    Esc отменяет перенос",385,682,670,19,White,true,64);
 }
 void ForestScene(){
 g.DrawImage(forest,0,0,1440,810);
 using(var shade=new SolidBrush(RGB(0x161537,s.Song?24:80)))g.FillRectangle(shade,0,0,1440,810);
 for(int j=0;j<43;j++){
 double theta=j*2.39996;double x=706+Math.Sin(theta)*(559+20*Math.Cos(j)),y=436+Math.Cos(theta)*(184+12*Math.Sin(j*9));
 if(x<327&&y>334&&y<506)continue;
 for(int m=0;m<1+j%3;m++)Sprite(s.Song&&m==0?25:24,x+16*m,y+5*Math.Sin(j*m),18+j%27-m*3);}
 if(s.Reward){
 for(int j=0;j<18;j++){double x=689+Math.Sin(j*8.2+t*.34)*370,y=373+Math.Cos(j*21+t*.51)*135;
 double wing=3+Math.Abs(Math.Sin(t*7+j))*5;Glow(x,y,24,Gold,180);
 Oval(Gold,x-wing,y,wing*2,11);Oval(White,x+wing,y,wing*2,11);}
 }
 for(int j=0;j<34;j++){double x=1340+Math.Sin(j*17)*19,y=160+(j*43+t*140)%95;Line(0xa9e4ff,x,y,x-4,y+14,2,90);}
 for(int j=0;j<72;j++){
 double x=151+(j*71)%1140+Math.Sin(t+j)*37,y=534-(j*49+t*19)%382;
 Glow(x,y,13,s.Song?Gold:0x84ffe6,153);Oval(White,x,y,3,3);}
 int[] icons={2,23,24,24,24,24,21,22};int[] h={186,132,73,77,74,53,70,70};
 bool drawn=false;
 foreach(int i in Enumerable.Range(0,8).OrderBy(k=>Island.Woods[k].Y)){
 var p=Island.Woods[i];int x=p.X,y=p.Y;
 if(!drawn&&s.Y<y){ForestPlayer();drawn=true;}
 Shadow(x,y,h[i]);if(i>=2&&i<=4){
 int c=new[]{0xff713d,0x69dbff,0xffda51}[i-2];bool lit=s.Song||(i==3&&s.Sequence>0)||(i==4&&s.Sequence>1);
 Glow(x,y-31,91,c,lit?255:119);
 Panel(x-55,y+5,110,30,14,Ink,c);
 Label(Island.ForestLabels[i],x-55,y+5,110,16,c,true,30);
 if(lit)Label("♫",x-25,y-121+Math.Sin(t*4)*6,50,27,Gold,true);}
 Sprite(icons[i],x,y-(i>=6?Math.Abs(Math.Sin(t*2))*9:0),i==5&&s.NextSpores>s.Clock?21:h[i],i==7);
 if(i==0)Glow(x,y-72,80,0x9880ff,177);
 if(i==1||i>=5){string str=i==1?"Нева":i==5?"Споры":Book.Pets[i-4];
 Panel(x-48,y+3,96,27,12,Ink,Trim);Label(str,x-48,y+3,96,15,White,true,27);}
 }
 if(!drawn)ForestPlayer();
 if(path.Count>0){var p=path.Last();Oval(Gold,p.X,p.Y,22,11);}
 }
 void ForestPlayer(){Shadow(s.X,s.Y,70);Sprite(moving&&((int)(walk/19)%2==1)?((int)(walk/19)%4==1?4:5):3,s.X,s.Y,114+Math.Sin(t*3)*2,facing<0);}
}
