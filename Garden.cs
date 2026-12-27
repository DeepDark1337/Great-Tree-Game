using System;
using System.Linq;
static class Garden {
 public static int Diversity(Save s){return s.Beds.Where(b=>b.Water).Select(b=>b.Kind).Distinct().Count();}
 static void Zone(Save s,int start,double[] v,double dt){
 double[] goal={15+48*s.Sun,14,14+22*s.Sun,15*(1-s.Sun),9,4};
 if(s.Stage==6){goal[1]+=18;goal[5]+=15;}
 if(s.Pets[0].Home)goal[5]+=12;if(s.Pets[1].Home)goal[4]+=18;
 if(s.Sites[2]>=0)goal[1]+=26;
 if(s.Pets[2].Home)goal[2]+=20;
 if(Expansion.Covered(s,start))goal[2]+=23;
 int bits=0;
 for(int i=start;i<start+4;i++){
 var b=s.Beds[i];if(b.Kind<0)continue;
 bits|=1<<b.Kind;
 double power=b.Water?45+Math.Min(18,b.Age):7;
 goal[Book.Plants[b.Kind].Axis]+=power;
 if(b.Water)goal[1]+=17;
 if(b.Kind==6)goal[3]+=power;
 if(b.Kind==7)goal[4]+=power;
 if(b.Kind==8)goal[2]-=power*.6;
 if(b.Kind==9)goal[5]+=power*.8;
 if(b.Kind==11)goal[3]+=power;
 if(b.Kind==1)goal[4]-=20;
 }
 for(;bits>0;bits>>=1)goal[5]+=(bits&1)*11;
 for(int i=0;i<6;i++)v[i]+=(Math.Max(0,Math.Min(100,goal[i]))-v[i])*(1-Math.Exp(-dt*.38));
 }
 public static void Tick(Save s,double dt){
 s.Clock+=dt/14;
 s.Energy=Math.Min(100,s.Energy+dt*.32);
 s.LightShow=Math.Max(0,s.LightShow-dt);
 Zone(s,0,s.West,dt);Zone(s,4,s.East,dt);
 for(int i=0;i<6;i++)s.Climate[i]=Math.Max(s.West[i],s.East[i]);
 for(int i=0;i<8;i++){
 var b=s.Beds[i];if(!b.Water||b.Ripe)continue;
 var v=i<4?s.West:s.East;
 bool roof=Expansion.Covered(s,i);
 if(b.Kind==5&&!roof&&s.Sun>.35)continue;
 double bonus=b.Kind==8?(100-v[2])/65:b.Kind==9?v[4]/75:b.Kind==10?Diversity(s)*.32:b.Kind==0?1-s.Sun:b.Kind==1?s.Sun*.65:b.Kind==2?(Diversity(s)>1?.75:0):b.Kind==3?v[4]/100:v[2]/100;
 b.Age+=dt*(1+(roof?.52:0)+bonus+(v[5]>60?.25:0)+v[1]*.002);
 }
 for(int i=0;i<4;i++){
 var p=s.Pets[i];if(!p.Home)continue;
 p.Joy=Math.Max(20,p.Joy-dt*.16);
 p.Work+=dt*(p.Joy>45?1:.5)*(i==1&&s.Climate[4]>26?1.75:1);
 if(p.Work>= (i==0?14:32)){p.Work=0;if(i==0)s.Flowers=Math.Min(40,s.Flowers+3);else if(i==3){s.Bag.Seeds[(int)(s.Clock*7)%6]++;p.Gifts++;}else if(i==1)p.Gifts=Math.Min(5,p.Gifts+1);}
 }
 }
 public static void Rest(Save s){
 double hours=s.Hour<6?7-s.Hour:31-s.Hour;
 for(double d=0;d<hours*14;d+=.5)Tick(s,Math.Min(.5,hours*14-d));
 s.Energy=100;
 }
 public static string Use(Save s,int i){
 var b=s.Beds[i];var bag=s.Bag;
 if(b.Ripe){
 if(b.Kind==11)bag.Seeds[11]++;int count=b.Kind==7&&(i<4?s.West:s.East)[2]>50?2:1;bag.Fruit[b.Kind]+=count;s.Harvest++;s.Discovered[b.Kind]=true;
 var name=Book.Plants[b.Kind].Name;bool moon=s.Sun<.3&&(i<4?s.West:s.East)[3]>35;
 if(moon)bag.Gold+=2;s.Beds[i]=new Bed();return name+"   +"+count+(moon?"   •   Лунная роса   +2 монеты":"");
 }
 if(s.Energy<3)return "Отдохни у дома или немного подожди";
 if(b.Kind<0){
 int k=s.Slot==8?s.Special:s.Slot-1;
 if(k<0||k>=12)return "Выбери семена клавишами 2–6";
 if(bag.Seeds[k]==0)return "Семена закончились. Загляни в лавку";
 bag.Seeds[k]--;b.Kind=k;s.Energy-=3;return "Посажено! Выбери лейку [1]";
 }
 if(!b.Water){if(s.Slot!=0)return "Ростку нужна вода [1]";
 b.Water=true;if(s.Can)foreach(var near in s.Beds.Skip(i/4*4).Take(4))if(near.Kind>=0)near.Water=true;s.Energy-=3;return "Земля увлажнена до сбора урожая";}
 return Book.Plants[b.Kind].Name+"   "+(int)(100*b.Age/Book.Plants[b.Kind].Time)+" %";
 }
 public static string Feed(Save s,int i){
 var p=s.Pets[i];
 if(p.Gifts>0){s.Bag.Wool+=p.Gifts;p.Gifts=0;return "Шерсть в рюкзаке. Её можно продать";}
 int k=Array.FindIndex(s.Bag.Fruit,x=>x>0);
 if(k<0)return "Принеси любой плод из сада";
 if(p.Home&&p.Joy>85)return Book.Pets[i]+" уже сыт"+
 (i==0?"а":"");
 s.Bag.Fruit[k]--;p.Home=true;p.Joy=100;
 if(i==0)s.Flowers=Math.Max(3,s.Flowers);
 return Book.Pets[i]+" теперь рядом!";
 }
 public static void Story(Save s){
 if(s.Stage==0&&s.Beds.Any(b=>b.Kind>=0))s.Stage++;
 if(s.Stage==1&&s.Beds.Any(b=>b.Water))s.Stage++;
 if(s.Stage==2&&s.Harvest>0)s.Stage++;
 if(s.Stage==3&&s.Pets[0].Home)s.Stage++;
 if(s.Stage==4&&Diversity(s)>=2)s.Stage++;
 }
}
