using System;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
partial class Game{
 Bitmap[] worlds=new Bitmap[6];
 void LoadRealms(){
 for(int k=2;k<=5;k++)using(var src=Read(new[]{"","","winter","sky","town","festival"}[k]))worlds[k]=new Bitmap(src,1440,810);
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
 for(int i=0;i<14;i++){
 double x=1057+Math.Cos(i*62+t)*77,y=557+Math.Sin(i*17+t)*24;
 Oval(0xb3f8ff,x,y,23,3,135);}
 for(int i=0;i<14;i++){
 double x=1204+Math.Cos(i*28+t*1.4)*79,y=224+Math.Sin(i*9+t*2)*35;
 Oval(0x5d361e,x,y,8,6);Oval(Gold,x+1,y,4,5);Oval(White,x,y-4,6,4,173);}
 if(s.Root)for(int k=0;k<22;k++)Sprite(k%3==0?25:24,339+k*9,524+Math.Sin(k*2)*23+k*4,33+k%9);
 for(int i=8;i<=10;i++){var p=Island.Spots[i];if(s.Reward||hover==i){
 Glow(p.X,p.Y-13,42,Mint,95);
 NamePlate(i==8?"Родник":i==9?"Питомник":"Пасека",p.X,p.Y+1,Mint);}}
 }
 void Decorate(){
 int c=new[]{Gold,0x9bffef,0xff9bcc}[s.Garlands];
 for(int j=0;j<14;j++){double x=255+j*66,y=198+Math.Sin(Math.PI*j/13)*83;
 if(j!=0)Line(0x45323e,x-66,198+Math.Sin(Math.PI*(j-1)/13)*83,x,y,2);
 Glow(x,y+9,30,c,145);Oval(c,x,y+9,13,19);Oval(White,x,y+9,6,12,187);}
 }
 void RealmScene(){
 int r=s.Realm;g.DrawImage(worlds[r],0,0,1440,810);
 if(r==2){
 for(int id=1;id<=3;id++){
 var site=Island.Spots[id];int px=site.X,py=site.Y;
 int dest=id==1?293:id==2?844:1213,dy=id==1?522:id==2?252:403;
 bool ready=s.Fires[id-1]==Atlas.Heat[id-1];
 Line(0x413344,px,py,dest,dy,13);Line(0x976149,px,py-2,dest,dy-2,9);
 Line(ready?0xffc369:0xb7c8d9,px,py-4,dest,dy-4,3);
 for(int m=0;m<6;m++){double v=(m*.17+t*.22)%1;double xx=px+(dest-px)*v,yy=py+(dy-py)*v;
 if(ready)Glow(xx,yy,18,Gold,173);}
 Shadow(px,py+9,172);
 for(int m=-4;m<=4;m++){int len=68-m*m*2;Line(0x332a37,px-len,py+6*m,px+len,py+6*m,9);
 Line(m%2==0?0x9d6045:0xb77e58,px-len,py+6*m-1,px+len,py+6*m-1,5);}
 for(int side=-1;side<=1;side+=2){Line(0x4d3538,px+side*53,py+13,px+side*53,py-8,12);Oval(White,px+side*53,py-9,17,8);}
 }
 for(int k=0;k<90;k++)Oval(White,(k*79+Math.Sin(t+k)*27)%1440,(k*37+t*(19+k%24))%690,3+k%4,3+k%4,189);
 if(s.Thaw)for(int j=0;j<28;j++){double v=(j*.173+t*.29)%1;Glow(468+j*23+Math.Sin(t+j)*38,511-212*v,44,0xdaf9ff,(int)(103*(1-v)));Sprite(33,387+j*26,558+Math.Cos(j*16)*21,22+j%31);}
 }
 if(r==3){
 for(int j=0;j<27;j++){double x=(1720+j*77+((s.Wind==0?-1:1)*t*66)%1650)%1650-144,y=188+(j*73)%429;
 Line(White,x,y,x+45,y-4,3,105);}
 for(int i=0;i<2;i++){int x=i==0?412:991;
 Label(s.Wind==1?"→  →":"←  ←",x-75,315,150,36,White,true);}
 if(s.Air)for(int j=0;j<24;j++)Sprite(34,562+j*12,472+Math.Sin(j*21)*16,21+j%21);
 }
 if(r==4){
 for(int j=0;j<3;j++)if((s.Lights&(1<<j))!=0){
 int x=new[]{160,735,1283}[j];Glow(x,295,153,0xffac45,156);Glow(x,295,38,Gold,216);}
 if(s.Glow)for(int j=0;j<45;j++)Sprite(35,370+j*16,537+Math.Sin(j*.16)*58+Math.Sin(j*13)*15,27+j%21);
 if(s.Keeper){Glow(720,232,237,Mint,128);Sprite(36,720,372,512);
 for(int j=0;j<55;j++)Oval(Gold,718+Math.Sin(j*7.2+t*.3)*318,103+(j*39+t*32)%414,5,6,194);}
 }
 if(r==5){Decorate();
 if(s.Festival==(int)(s.Clock/24)){
 for(int i=0;i<84;i++){double x=(i*83+Math.Sin(i+t)*29)%1440,y=(i*71+t*82)%623;Oval(i%2==0?Gold:Mint,x,y,5,11,213);}
 for(int j=0;j<7;j++)Sprite(new[]{6,7,21,22,30,31,32}[j],475+82*j,453+Math.Sin(t*3+j)*14,69);}
 }
 bool hero=false;
 foreach(int i in Enumerable.Range(0,5).OrderBy(i=>Island.Spots[i].Y)){
 var p=Island.Spots[i];int x=p.X,y=p.Y;
 if(!hero&&s.Y<y){ForestPlayer();hero=true;}
 Shadow(x,y,76);
 if(i==0){Sprite(2,x,y,r==3?109:143);Glow(x,y-54,66,0xb393ff,178);}
 else if(r==2){
 if(i==4)Sprite(30,x,y+Math.Sin(t)*3,91);
 else{int v=s.Fires[i-1];Sprite(27,x,y,103);
 Glow(x,y-36,29+v*21,0xff8728,50+v*57);
 NamePlate(new string('✦',Atlas.Heat[i-1])+"   "+v,x,y-137,v==Atlas.Heat[i-1]?Mint:Gold);}
 }
 else if(r==3){
 Sprite(i==1?19:i==2?28:i==3?29:31,x,y+(i==4?Math.Sin(t*2)*8:0),i==4?71:97);
 if(i==3)NamePlate("Колокол",x,y+5);if(i==2)NamePlate(s.Wind==0?"← Запад":"Восток →",x,y+2);
 }
 else if(r==4){
 if(i==4){Sprite(32,x,y+Math.Sin(t*3)*7,100);Glow(x,y-46,80,Mint,85);}
 else{bool lit=(s.Lights&(1<<(i-1)))!=0;Sprite(29,x,y,114);if(lit)Glow(x-14,y-73,102,Gold,235);else Oval(0x342b48,x-14,y-73,51,48,198);}
 }else{
 if(i==4){Glow(x,y-15,24,Gold,144);Oval(Gold,x,y-15,7,7);}
 else Sprite(i==1?29:i==2?17:23,x,y,i==2?72:112);
 }
 if(i==0||hover==i||r==3&&i==1||r==5&&i==2||i==4&&r!=5)NamePlate(i==0?"Домой":Atlas.Labels[r][i],x,y+9);
 }
 if(!hero)ForestPlayer();
 if(path.Count>0){var p=path.Last();Oval(Gold,p.X,p.Y,22,11);}
 }
}
