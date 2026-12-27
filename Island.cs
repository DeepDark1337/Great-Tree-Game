using System;
using System.Drawing;
using System.Linq;
static partial class Island {
 public static Point[] Spots={
 new Point(730,478),new Point(850,478),new Point(675,567),new Point(795,567),
 new Point(970,478),new Point(1090,478),new Point(915,567),new Point(1035,567),
 new Point(550,345),new Point(266,350),new Point(1150,356),
 new Point(345,511),new Point(487,511)};
 public static string[] Names={"Дом  ·  Спать до утра","Лавка Миры","Арка Древа","Плюша","Зефир"};
 static Point[] shore={new Point(130,315),new Point(420,265),new Point(1120,257),new Point(1320,308),new Point(1310,397),new Point(1210,475),new Point(1150,551),new Point(1030,620),new Point(828,673),new Point(630,666),new Point(483,619),new Point(330,586),new Point(160,543),new Point(120,438)};
 public static bool Free(double x,double y){
 if(x<120||x>1320||y<257||y>673)return false;
 bool inside=false;
 for(int i=0,j=shore.Length-1;i<shore.Length;j=i++){
 Point a=shore[i],b=shore[j];
 if((a.Y>y)!=(b.Y>y)&&x<(b.X-a.X)*(y-a.Y)/(b.Y-a.Y)+a.X)inside=!inside;
 }
 if(!inside)return false;
 if(y<350&&x>408&&x<686||y<355&&x>170&&x<363||y<360&&x>1040&&x<1260)return false;
 if(y>414&&y<518&&x>261&&x<550)return false;
 for(int i=0;i<8;i++)if(Math.Abs(y-Spots[i].Y)<24&&Math.Abs(x-Spots[i].X+(y-Spots[i].Y)*.5)<55)return false;
 return true;
 }
 public static int Nearest(double x,double y){
 int hit=-1;double d=114;
 for(int i=0;i<Spots.Length;i++){double n=Dist(x,y,Spots[i]);if(n<d){hit=i;d=n;}}
 return hit;
 }
 public static int Pick(int x,int y){
 for(int i=7;i>=0;i--){var a=Spots[i];if(Math.Abs(x-a.X)<57&&y>a.Y-58&&y<a.Y+28)return i;}
 if(y>=410&&y<=529&&x>=258&&x<=555)return x<417?11:12;
 for(int i=8;i<11;i++){var a=Spots[i];if(Math.Abs(x-a.X)<(i==8?146:108)&&y<=a.Y+12&&y>a.Y-(i==8?260:182))return i;}
 return -1;
 }
}
