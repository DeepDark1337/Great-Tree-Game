using System;
using System.Drawing;
using System.Linq;
static partial class Island {
 public static Save World;
 public static Point[] Spots { get{return World.Realm>1?Atlas.Nodes[World.Realm]:World.Forest?Woods:Farm;} }
 public static Point[] Woods={new Point(245,327),new Point(793,410),new Point(439,413),new Point(705,501),new Point(936,381),new Point(989,494),new Point(535,314),new Point(1080,305),new Point(1081,563),new Point(461,568),new Point(1193,232)};
 public static string[] ForestLabels={"К арке фермы","Нева • травница","Огонь","Луна","Солнце","Собрать споры","Искра • дракон","Охра • лиса","Набрать воды","Грибная грядка","Пасека • медовая роса"};
 public const int Mira=17;
 public static Point[] Farm=Enumerable.Range(0,8).Select(BedsView.Anchor).Concat(new[]{
 new Point(550,345),new Point(266,350),new Point(1150,356),
 new Point(345,511),new Point(487,511)}).Concat(Expansion.Lots).Concat(new[]{new Point(382,383)}).ToArray();
 public static string[] Names={"Дом  ·  Спать до утра","Лавка Миры","Арка Древа","Плюша","Зефир"};
 static Point[] shore={new Point(130,315),new Point(420,265),new Point(1120,257),new Point(1320,308),new Point(1310,397),new Point(1210,475),new Point(1150,551),new Point(1030,620),new Point(828,673),new Point(630,666),new Point(483,619),new Point(330,586),new Point(160,543),new Point(120,438)};
 public static bool Free(double x,double y){
 if(World.Forest){
 if(World.Realm>1)return Atlas.Walk(World.Realm,x,y);
 if(x<162||x>1250||y>653||y<250||y<303&&x<462||x<385&&y>407||x<574&&y>542||x>989&&y>450||x>1155&&y>362||x>904&&y>537||x<638&&y>603||x>610&&x<680&&y>344&&y<425)return false;
 for(int i=0;i<6;i++)if(Dist(x,y,Woods[i])<(i==0?69:43))return false;
 return true;
 }
 for(int j=0;j<4;j++)if(World.Sites.Contains(j)&&Math.Abs(x-Expansion.Lots[j].X)<63&&Math.Abs(y-Expansion.Lots[j].Y+12)<35)return false;
 if(x<120||x>1320||y<257||y>673)return false;
 bool inside=false;
 for(int i=0,j=shore.Length-1;i<shore.Length;j=i++){
 Point a=shore[i],b=shore[j];
 if((a.Y>y)!=(b.Y>y)&&x<(b.X-a.X)*(y-a.Y)/(b.Y-a.Y)+a.X)inside=!inside;
 }
 if(!inside)return false;
 if(y<350&&x>408&&x<686||y<355&&x>170&&x<363||y<360&&x>1040&&x<1260)return false;
 if(y>414&&y<518&&x>261&&x<550)return false;
 return Dist(x,y,Farm[Mira])>=31&&!BedsView.Blocks(x,y);
 }
 // A pre-0.3.9 save can occupy the new footprint of a resident.
 public static void RestoreResidentSpace(Save save){
  if(save.Realm>1)return;
  Point p=save.Forest?Woods[1]:Farm[Mira];
  if(Dist(save.X,save.Y,p)>=(save.Forest?43:31))return;
  for(int d=1;d<=96;d++)foreach(int sign in new[]{1,-1}){
   if(Free(save.X+sign*d,save.Y)){save.X+=sign*d;return;}
   if(Free(save.X,save.Y+sign*d)){save.Y+=sign*d;return;}
  }
 }
 public static int Nearest(double x,double y){
 int hit=-1;double d=114;
 for(int i=0;i<Spots.Length;i++){if(i>=13&&i<Mira&&!World.Sites.Contains(i-13))continue;double n=Dist(x,y,Spots[i]);if(n<d){hit=i;d=n;}}
 return hit;
 }
 public static int Pick(int x,int y){
 if(World.Forest){
 for(int i=0;i<Spots.Length;i++){
  var p=Spots[i];
  int height=i==0?170:i==1||i==4&&World.Realm==4||i==3&&World.Realm==5?127:World.Realm>1?112:88;
  if(Math.Abs(x-p.X)<(i==0?68:54)&&y>p.Y-height&&y<p.Y+26)return i;
  if(World.Realm==3&&i==2&&y>p.Y-92&&y<p.Y-44&&(x-p.X)*(World.Wind==1?1:-1)>0&&Math.Abs(x-p.X)<81)return i;
 }
 return -1;
 }
 if(Math.Abs(x-Farm[Mira].X)<32&&y>Farm[Mira].Y-120&&y<Farm[Mira].Y+15)return Mira;
 for(int i=0;i<4;i++)if(World.Sites.Contains(i)&&Math.Abs(x-Expansion.Lots[i].X)<73&&y<=Expansion.Lots[i].Y+8&&y>=Expansion.Lots[i].Y-120)return 13+i;
 for(int i=7;i>=0;i--)if(BedsView.Contains(i,x,y,true))return i;
 for(int i=7;i>=0;i--){
  var p=Farm[i];var bed=World.Beds[i];
  if(bed.Kind>=0&&y>=p.Y-58&&y<p.Y-31&&Math.Abs(x-p.X)<45)return i;
 }
 if(y>=410&&y<=529&&x>=258&&x<=555)return x<417?11:12;
 for(int i=8;i<11;i++){var a=Spots[i];if(Math.Abs(x-a.X)<(i==8?146:108)&&y<=a.Y+12&&y>a.Y-(i==8?260:182))return i;}
 return -1;
 }
}
