using System;
using System.Linq;
using System.Drawing;
static class Expansion {
 public static readonly string[] Plans={"Теплица","Мастерская","Фонтан","Клумба"};
 public static readonly int[] Price={26,15,18,6};
 public static readonly string[] Effects={"Ускоряет рост с выбранной стороны. Гриб растёт и днём.","Скрещивание плодов и улучшение лейки.","Добавляет по 26 влаги обеим половинам сада.","На клумбу слетаются золотые мотыльки."};
 public static readonly int[] Icons={18,19,20,25};
 public static readonly Point[] Lots={new Point(764,338),new Point(939,338),new Point(179,433),new Point(1238,421)};
 public static readonly int[,] Cross={{0,2,6},{3,4,7}};
 public static bool Covered(Save s,int bed){return s.Sites[0]>=0&&s.Sites[0]%2==bed/4;}
 public static string Place(Save s,int id,int slot){
 if(s.Sites.Contains(slot))return "Участок уже занят";
 if(Island.Dist(s.X,s.Y,Lots[slot])<90)return "Сначала отойди от площадки";
 if(s.Sites[id]<0){
 if(s.Bag.Gold<Price[id])return "Не хватает монет";
 s.Bag.Gold-=Price[id];}
 s.Sites[id]=slot;return Plans[id]+" • "+(slot%2==0?"запад":"восток");
 }
 public static string Mix(Save s,int r){
 int a=Cross[r,0],b=Cross[r,1],result=Cross[r,2];
 if(s.Sites[1]<0)return "Построй мастерскую";
 if(s.Bag.Fruit[a]<1||s.Bag.Fruit[b]<1)return "Нужны оба плода";
 s.Bag.Fruit[a]--;s.Bag.Fruit[b]--;s.Bag.Seeds[result]+=2;
 return Book.Plants[result].Name+" • +2 семени";
 }
 public static string Title(Save s){
 if(s.Stage<6)return Book.Titles[s.Stage];
 if(s.Reward)return Atlas.Title(s);
 if(!s.Met)return "За порогом";
 if(!s.Song)return "Мелодия грибницы";
 if(!s.Reward)return "Сад для Невы";
 return "Сердце леса";
 }
 public static string Goal(Save s){
 if(s.Stage<6)return Book.Hints[s.Stage];
 if(!s.Met)return s.Forest?"Найди травницу Неву на поляне у тропинки.":"Пройди через арку к травнице Неве.";
 if(!s.Song&&!s.Forest)return "Вернись в лес через арку. Нева ждёт тебя.";
 if(!s.Song)return "Повтори мелодию трёх грибов по подсказке Невы.   "+s.Sequence+" / 3";
 if(s.Reward)return Atlas.Goal(s);
 if(s.Bag.Fruit[6]>0)return "Отнеси плод Лунного хора Неве в лес.";
 if(s.Bag.Seeds[6]>0||s.Beds.Any(b=>b.Kind==6))return "Вырасти Лунный хор. Выбор семян — R.";
 if(s.Sites[1]<0)return "На ферме построй мастерскую через B.";
 return "В мастерской соедини клубнику и подсолнух.";
 }
 public static string Ring(Save s,int i){
 if(!s.Met)return "Спроси у Невы, как разбудить грибницу";
 if(s.Song)return "Грибница тихо напевает";
 if(i!=new[]{1,2,0}[s.Sequence]){s.Sequence=0;return "Тишина… Начни заново с луны";}
 if(++s.Sequence==3){s.Song=true;s.Fern=2;s.Bag.Seeds[5]+=3;s.Bag.Gold+=18;s.Bag.Seeds[0]++;s.Bag.Seeds[2]++;return "Лес ожил! +18 монет и семена для сада";}
 return "Гриб откликнулся   •   "+s.Sequence+" / 3";
 }
}
