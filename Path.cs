using System;
using System.Collections.Generic;
using System.Drawing;
static partial class Island {
 public static double Dist(double x,double y,Point p){return Math.Sqrt((p.X-x)*(p.X-x)+(p.Y-y)*(p.Y-y)*2);}
 public static Queue<Point> Route(double x,double y,Point end,bool interact){
 var start=new Point((int)Math.Round(x/10)*10,(int)Math.Round(y/10)*10);
 var prev=new Dictionary<Point,Point>();var open=new Queue<Point>();open.Enqueue(start);prev[start]=start;
 Point best=start;double min=Dist(x,y,end);
 while(open.Count>0){
 var a=open.Dequeue();double d=Dist(a.X,a.Y,end);
 if(d<min){best=a;min=d;}if(d<(interact?76:8))break;
 for(int i=0;i<8;i++){
 var p=new Point(a.X+10*dx[i],a.Y+10*dy[i]);
 if(!prev.ContainsKey(p)&&Free(p.X,p.Y)&&Free((p.X+a.X)/2,(p.Y+a.Y)/2)){prev[p]=a;open.Enqueue(p);}
 }
 }
 var path=new Stack<Point>();for(var a=best;a!=start;a=prev[a])path.Push(a);
 return new Queue<Point>(path);
 }
 static int[] dx={1,-1,0,0,1,-1,1,-1},dy={0,0,1,-1,1,1,-1,-1};
}
