using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
partial class Game {
 Graphics g;Bitmap land;Bitmap[] a=new Bitmap[37];Bitmap portrait;
 Bitmap Read(string name){using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))using(var im=new Bitmap(stream))return new Bitmap(im);}
 void LoadArt(){
 LoadExpansion();using(var bg=Read("land"))land=new Bitmap(bg,1440,810);
 int[][] boxes={
 new[]{6,4,179,172},new[]{192,23,163,151},new[]{366,12,171,166},
 new[]{50,183,96,174},new[]{224,183,100,174},new[]{406,183,101,174},
 new[]{45,376,102,141},new[]{190,375,157,137},new[]{381,361,135,174},
 new[]{10,12,164,158},new[]{195,11,152,156},new[]{365,6,169,163},
 new[]{18,183,156,149},new[]{190,181,156,155},new[]{387,216,120,96},
 new[]{6,360,176,151},new[]{188,351,171,164},new[]{383,340,128,179}};
 for(int j=0;j<2;j++)using(var src=Read(j==0?"actors":"plants")){
 for(int i=j*9;i<j*9+9;i++){
 var b=boxes[i];float f=src.Width/540f;
 a[i]=src.Clone(new Rectangle((int)(b[0]*f),(int)(b[1]*f),(int)(b[2]*f),(int)(b[3]*f)),PixelFormat.Format32bppPArgb);
 }}
 portrait=a[3].Clone(new Rectangle(0,0,a[3].Width,a[3].Width),PixelFormat.Format32bppPArgb);
 }
 static Color RGB(int c,int op=255){return Color.FromArgb(Math.Max(0,Math.Min(255,op)),Color.FromArgb(c));}
 void Oval(int c,double x,double y,double w,double h,int op=255){using(var b=new SolidBrush(RGB(c,op)))g.FillEllipse(b,(float)(x-w/2),(float)(y-h/2),(float)w,(float)h);}
 void Line(int c,double x,double y,double X,double Y,float width,int op=255){using(var p=new Pen(RGB(c,op),width){StartCap=LineCap.Round,EndCap=LineCap.Round})g.DrawLine(p,(float)x,(float)y,(float)X,(float)Y);}
 void Glow(double x,double y,int radius,int c,int op){
 if(op<=0)return;
 using(var p=new GraphicsPath()){p.AddEllipse((float)x-radius,(float)y-radius,2*radius,2*radius);
 using(var b=new PathGradientBrush(p){CenterColor=RGB(c,op),SurroundColors=new[]{RGB(c,0)}})g.FillPath(b,p);}
 }
 void Sprite(int i,double x,double y,double height,bool flip=false){
 var im=a[i];int h=(int)height,w=(int)(height*im.Width/im.Height);
 g.DrawImage(im,new Rectangle((int)x+(flip?w/2:-w/2),(int)y-h,flip?-w:w,h));
 }
 void Shadow(double x,double y,double width){Oval(0x22192c,x,y,width,width*.22,76);Oval(0x271725,x,y,width*.7,width*.14,65);}
 void Fence(int x,int y,int n){
 for(int j=0;j<2;j++){int z=y-9-16*j;Line(0x3d2830,x,z,x+n*69,z,11);Line(0x975c39,x,z-1,x+n*69,z-1,8);Line(0xe8b16a,x,z-4,x+n*69,z-4,2);}
 for(int i=0;i<=n;i++){int X=x+i*69;Shadow(X,y,30);Line(0x392330,X,y,X,y-35,14);Line(0x9c6143,X,y-1,X,y-35,10);Line(0xd69358,X-3,y-1,X-3,y-34,3);Oval(0xffce87,X,y-36,12,6);Oval(0x48302f,X,y-22,4,4);}
 }
 void Plot(int i){
 var p=Island.Spots[i];int x=p.X,y=p.Y;var b=s.Beds[i];
 Point[] pts={new Point(x-39,y-26),new Point(x+67,y-26),new Point(x+39,y+26),new Point(x-67,y+26)};
 using(var f=new SolidBrush(RGB(b.Water?0x573a3d:0x895334)))g.FillPolygon(f,pts);
 var r=new Random(i+24);
 for(int j=0;j<68;j++){int v=r.Next(-22,23);Oval(j%3==0?0x281c25:0xfbc082,x+r.Next(-47,47)-v*.54,y+v,r.Next(2,9),r.Next(2,5),r.Next(25,110));}
 for(int j=0;j<4;j++){var l=pts[j];var m=pts[(j+1)%4];Line(0x392433,l.X,l.Y+3,m.X,m.Y+3,10);Line(0xb57c4c,l.X,l.Y,m.X,m.Y,7);Line(0xf1bb79,l.X,l.Y-2,m.X,m.Y-2,2);Oval(0x483136,l.X,l.Y,5,4);}
 if(hover==i)using(var pen=new Pen(RGB(0xffeb99),3))g.DrawPolygon(pen,pts);
 }
 void Crop(int i){
 var p=Island.Spots[i];var b=s.Beds[i];if(b.Kind<0)return;
 double x=p.X,y=p.Y;double k=Math.Min(1,b.Age/Book.Plants[b.Kind].Time);
 for(int j=-1;j<=1;j++){
 double X=x+30*j+Math.Sin(t*2+i+j)*1.4,Y=y+10-j*6;
 Shadow(X,Y,34);if(b.Kind==0||b.Kind==4)Glow(X,Y-13,39,b.Kind==0?0x88caff:0xff8424,(int)(145*k));
 Sprite(k<.32?14:CropIcon(b.Kind),X,Y,(j==0?1:.76)*(b.Water?25+44*k:17));
 }
 if(!b.Water){Oval(0x28233a,x,y-34,26,26);Sprite(15,x,y-24,20);}
 else if(b.Ripe){Label("✦",x-13,y-94+3*Math.Sin(t*3),26,24,Gold,true);}
 else {Line(0x301f2c,x-19,y+19,x+19,y+19,6);Line(0xa6e7a1,x-19,y+19,x-19+38*k,y+19,4);}
 if(b.Kind==5&&s.Sun>.35&&!Expansion.Covered(s,i))Label("z Z",x-10,y-68,44,17,White,true);
 if((b.Kind==2||b.Kind==6)&&k>.3)Label("♫",x+17,y-60-16*Math.Sin(t),30,21,Gold,true);
 }
 void Critter(int i){
 var pet=s.Pets[i];double z=t*(i==0?1.4:.8);
 bool sleep=s.Sun<.16&&s.Climate[3]<35;
 double x=(i==0?343:480)+(sleep?0:Math.Sin(z)*41),y=466+Math.Cos(z*.7)*7;
 if(pet.Home&&!sleep){
 double f=.5+.5*Math.Sin(z*.29);
 if(i==0){x+=Math.Min(f*2,1)*(408-x)+Math.Max(0,f-.5)*365;y+=Math.Min(1,f*2)*95;}
 else{x+=f*385;y-=f*89;}
 }
 pet.X=x;pet.Y=y;
 Shadow(x,y,65);Sprite(6+i,x,y-(sleep?0:i==0?Math.Max(0,Math.Sin(t*8))*9:12+6*Math.Sin(t*3)),i==0?60:68,Math.Cos(z)<0);
 if(sleep||pet.Gifts>0)Label(sleep?"z Z":"+ шерсть",x-49,y-98,98,16,Gold,true);
 }
 void Ecology(int zone,double[] v){
 double x=zone==0?690:1050;
 if(v[4]>26){double up=(v[4]-26)*1.45;
 for(int j=0;j<3;j++){double X=(zone==0?53:1260)+j*52,Y=693-up+j*24+Math.Sin(t+j)*5;
 Glow(X,Y,66,0xdcdfff,100);
 for(int m=0;m<11;m++){double a1=X+Math.Sin(m*17)*36,b1=Y+Math.Cos(m*19)*9;
 Oval(0xcabbef,a1,b1,38,22,109);Oval(0xfff4fd,a1,b1-4,36,17,118);}
 Sprite(12,X,Y-7,42);}}
 if(v[0]>72)for(int j=0;j<5;j++)using(var pen=new Pen(RGB(new[]{0xff8175,0xffcb74,0xf5fa89,0x92ffd9,0x95bbff}[j],(int)((v[0]-72)*5)),5))g.DrawArc(pen,(float)x-179+j*5,138+j*5,358-10*j,240-10*j,190,160);
 for(int j=0;j<32;j++){
 double X=x+Math.Sin(j*37.55+t*.4)*168,Y=484+Math.Cos(t*.66+j*7.71)*147;
 if(v[3]>35&&j<v[3]*.28){Glow(X,Y,15,0x78cfff,145);Oval(0xd1ffff,X,Y,4,4);}
 if(j<v[2]*.18-7){double w=3+2*Math.Sin(t*12+j);Oval(0xff743d,X-w,Y,w*2,8);Oval(0xffd65c,X+w,Y,w*2,8);}
 if(j<v[5]*.08-3){double a1=5*Math.Sin(t*7+j);Line(0x3a3144,X-9,Y-a1-180,X,Y-180,3);Line(0x3a3144,X+9,Y-a1-180,X,Y-180,3);}
 }
 }
 void Scene(){
 if(s.Realm>1){RealmScene();return;}if(s.Forest){ForestScene();return;}
 g.DrawImage(land,0,0,1440,810);
 for(int j=0;j<18;j++){double X=30+(j*427+t*8)%1500,Y=29+(j*29)%95;Oval(0xffecf5,X,Y,182,26,21);}
 for(int j=0;j<40;j++){double q=(t*.45+j*.126)%1;Oval(0xe6feff,150+q*178+Math.Cos(j*12)*26,613+q*74+Math.Sin(j*7)*14,8,3,170);}
 Shadow(550,333,376);Sprite(0,550,350,315);
 Shadow(266,342,229);Sprite(1,266,355,199);
 Shadow(1150,349,280);Sprite(2,1150,363,232);
 Fence(267,428,4);
 foreach(int fx in new[]{267,543})for(int j=0;j<2;j++){
 int yy=419-j*16;
 Line(0x382637,fx,yy,fx,yy+87,10);Line(0xae724b,fx,yy,fx,yy+87,6);Line(0xebb073,fx-2,yy,fx-2,yy+87,2);}
 for(int z=0;z<24;z++)Sprite(z%3==0?11:14,288+z*10,433+Math.Sin(z)*5,13+z%8);
 for(int i=0;i<8;i++)Plot(i);
 for(int i=0;i<s.Flowers+(s.Stage==6?90:0);i++){
 double x=490+(i*137)%642,y=614+Math.Sin(i*35)*17-100*Math.Abs((x-790)/850);
 if(i%2==0&&s.Stage==6){x=925+i*47%311;y=367+Math.Cos(i)*15;}
 Sprite(i%3==0?9:11,x+2*Math.Sin(t+i),y,17+i%14);
 }
 var order=new List<KeyValuePair<double,Action>>();
 Action<double,Action> add=(y,f)=>order.Add(new KeyValuePair<double,Action>(y,f));
 for(int i=0;i<8;i++){int id=i;add(Island.Spots[i].Y+12,()=>Crop(id));}
 add(515,()=>{Fence(267,515,1);Fence(474,515,1);});add(520,()=>{Critter(0);Critter(1);});
 add(s.Y,()=>{Shadow(s.X,s.Y,67);int step=(int)(walk/19)%4;if(s.Sun>=.95)Sprite(moving&&step%2==1?(step==1?4:5):3,s.X,s.Y-(moving?Math.Abs(Math.Sin(walk/12))*5:0),118+Math.Sin(t*3)*1.1,facing<0);});
 int[] lamps={190,557,1184};int[] ly={529,615,473};
 for(int j=0;j<3;j++){int k=j;add(ly[k],()=>{Shadow(lamps[k]-12,ly[k],50);Sprite(8,lamps[k],ly[k],104);});}
 Buildings(add);
 foreach(var item in order.OrderBy(p=>p.Key))item.Value();
 double night=1-s.Sun;
 using(var shade=new SolidBrush(RGB(0x111538,(int)(night*123))))g.FillRectangle(shade,0,0,1440,810);
 if(night>.05){Glow(s.X,s.Y-51,93,0xffcb91,(int)(night*79));Sprite(moving&&((int)(walk/19)%2==1)?((int)(walk/19)%4==1?4:5):3,s.X,s.Y-(moving?Math.Abs(Math.Sin(walk/12))*5:0),118+Math.Sin(t*3)*1.1,facing<0);}
 for(int j=0;j<3;j++){Glow(lamps[j]+18,ly[j]-45,104,0xffad43,(int)(76+night*110+Math.Sin(t*3+j)*8));Glow(lamps[j]+18,ly[j]-45,21,0xffe292,240);}
 foreach(var p in new[]{new Point(478,262),new Point(584,175),new Point(641,212),new Point(272,260),new Point(552,290)}){Glow(p.X,p.Y,67,0xff9c38,134);Glow(p.X,p.Y,23,0xffdb7a,190);}
 if(s.Stage<5){Oval(0x201831,1150,269,98,116,186);for(int j=0;j<12;j++){double x=1101+9*j,y=252+Math.Sin(j*Math.PI/11)*26;Oval(0x221b2f,x,y,14,10);Oval(0xc09872,x,y,11,7);Oval(0x402f3c,x,y,7,4);}
 Panel(1136,270,28,26,6,0x694532,0xf7c483);Oval(0x24192b,1150,281,8,10);}
 else{Glow(1150,267,127,0x9072ff,180);Sprite(17,1150,308+7*Math.Sin(t*2),85);}
 if(s.Stage==6){
 Glow(1150,277,140,0x71ebfe,117);
 for(int i=0;i<70;i++){double q=(i*.067+t*.22)%1;double x=1150+Math.Sin(i*31+t)*123;Oval(0xb3fcff,x,356-265*q,4,5,(int)(230*(1-q)));}
 if(s.LightShow>0)using(var pen=new Pen(RGB(0xffebb6,(int)(s.LightShow*27)),7)){float r=(float)(6-s.LightShow)*220;g.DrawEllipse(pen,1150-r,270-r,r*2,r*2);}
 }
 Ecology(0,s.West);Ecology(1,s.East);
 for(int i=0;i<8;i++)if(s.Beds[i].Kind==0&&s.Beds[i].Water)Glow(Island.Spots[i].X,Island.Spots[i].Y-21,76,0x6ecfff,(int)(night*106));
 if(s.Keeper)Decorate();
 if(water>0)for(int j=0;j<15;j++){double u=(j*.07+t*2)%1;Point p=Island.Spots[wet];Oval(0xa3edff,s.X+(p.X-s.X)*u+Math.Sin(j)*15,s.Y-44+(p.Y-s.Y+44)*u-65*Math.Sin(u*Math.PI),5,8);}
 if(path.Count>0){var p=path.Last();Oval(0xffeda3,p.X,p.Y,22,11,160);}
 }
}
