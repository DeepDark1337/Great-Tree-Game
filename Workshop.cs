using System;
using System.Linq;
using System.Drawing;
partial class Game {
 void ForestMap(){
 g.DrawImage(forest,345,198,750,422);
 for(int i=0;i<8;i++){var p=Island.Woods[i];int x=345+(int)(p.X*.52),v=198+(int)(p.Y*.52);
 if(i==1)Resident(Neva,x,v,54,true);else Sprite(new[]{2,0,24,24,24,24,21,22}[i],x,v,54);
 Label(Island.ForestLabels[i].Split(' ')[0],x-60,v,120,15,White,true);}
 Oval(Gold,345+s.X*.52,198+s.Y*.52,19,19);Oval(Ink,345+s.X*.52,198+s.Y*.52,10,10);
 Label("На западе — дорога домой. На востоке растут лесные споры.",345,638,750,17,Gold,true);
 }
 bool ExpansionMenu(){
 string title=page=="build"?"Обустройство сада":page=="mix"?"Мастерская":page=="rare"?"Редкие семена":page=="mira"?"Мира  •  хозяйка лавки":page=="fern"?"Нева  •  травница":null;
 if(title==null)return false;
 Panel(297,96,846,625,32,Ink,Trim,249);Label(title,344,123,580,31,Gold);
 Button("Esc   Закрыть",935,129,166,Dismiss);
 var bag=s.Bag;
 if(page=="build"){
 Label("Монеты   "+bag.Gold+"      •      Выбери постройку, затем место на ферме",345,186,758,17,Mint);
 for(int i=0;i<4;i++){int k=i,y=244+i*99;
 Sprite(Expansion.Icons[i],391,y+70,79);
 Label(Expansion.Plans[i],457,y-6,383,21);Label(Expansion.Effects[i],457,y+24,411,16,Mint,false,50);
 Button(s.Sites[i]<0?"Построить   −"+Expansion.Price[i]:"Переместить",901,y+12,189,()=>{Dismiss();placing=k;},s.Sites[i]<0);
 }
 }else if(page=="mix"){
 Label("Два плода дают два семени. Выбрать гибрид для посадки можно через R.",344,198,763,17,Mint);
 for(int i=0;i<2;i++){
 int k=i,y=272+i*111,u=Expansion.Cross[i,0],v=Expansion.Cross[i,1];
 Sprite(9+u,378,y+61,60);Sprite(9+v,454,y+61,60);Sprite(25+i,548,y+64,75);
 Label(Book.Plants[6+i].Name,603,y-3,265,21,Gold);
 Label("Плоды в сумке   "+bag.Fruit[u]+" и "+bag.Fruit[v],603,y+33,256,16);
 Button("Скрестить",874,y+12,204,()=>{Say(Expansion.Mix(s,k));SaveNow();},true);
 }
 Label("Лейка дождя",347,514,465,22,Gold);Label("Один полив увлажняет четыре грядки с одной стороны.",347,552,505,16);
 Button(s.Can?"Улучшено":"Шерсть 1   •   −12",872,532,210,()=>{if(s.Can)return;if(bag.Gold<12||bag.Wool<1){Say("Не хватает шерсти или монет");return;}bag.Wool--;bag.Gold-=12;s.Can=true;SaveNow();});
 }else if(page=="rare"){
 Label("Споры   "+s.Spore+"      •      Монеты   "+bag.Gold+"      •      Продать урожай Мире можно с фермы",342,190,760,16,Mint);
 Button("Семена миров",668,128,219,()=>Menu("worldseeds"));
 for(int i=5;i<=7;i++){
 int k=i,y=250+(i-5)*98;var p=Book.Plants[i];Sprite(CropIcon(i),386,y+70,78);
 Label(p.Name+"   ·   "+bag.Seeds[i]+" сем.   /   "+bag.Fruit[i]+" пл.",444,y-2,417,19,Gold);
 Label(p.Note,444,y+26,389,16,White,false,47);
 Button("Выбрать",851,y,225,()=>{if(s.Forest){Say("Грядки находятся на ферме");return;}if(bag.Seeds[k]<1){Say(k==5?"Собери споры в Грибном лесу":"Соедини плоды в мастерской");return;}s.Special=k;s.Slot=8;Dismiss();Say(p.Name);},true);
 Button("Продать   +"+p.Price,851,y+47,225,()=>{if(s.Forest){Say("Вернись на ферму");return;}Say(bag.Trade(k,true)?"Мира купила плод":"Нет плода");});
 }
 for(int i=2;i<4;i++)Label(Book.Pets[i]+"   •   "+Book.Habits[i]+"   •   "+(s.Pets[i].Home?"Сытость "+(int)s.Pets[i].Joy+" %":"Ждёт в лесу"),349,557+(i-2)*37,750,18,Mint);
 }else{
 bool mira=page=="mira";
 Resident(mira?Mira:Neva,472,488,237,true);
 int friend=mira?s.Mira:s.Fern;
 Label("Дружба   "+friend+" / 3",620,218,449,20,Mint);
 string speech=mira?(friend==0?"Бабушка продавала здесь семена. После раскола она сняла колокольчик с лавки. Сказала, что без птиц ему некому звенеть. Поможешь вернуть музыку?":friend==1?"Принеси поющий подсолнух. Я посажу его у прилавка и снова повешу колокольчик.":friend==2?"Слышишь? Птицы уже вернулись. Покажи мне Солнцекат из тыквы и жар-лилии. Бабушка считала этот гибрид сказкой.":"Вчера я положила Солнцекат на окно. Всю ночь у лавки грелись мотыльки. Кажется, бабушкина сказка продолжается.") :
 (s.Reward?"Грибница вновь связала два берега. Когда я засыпаю, то слышу, как у тебя на ферме поют цветы.":s.Song?"Слышу корни! Но голос пока слаб. Соедини лунную клубнику с поющим подсолнухом в мастерской. Принеси плод Лунного хора.":"Мы так долго собирали свет, что забыли про тьму. Корни перестали слышать друг друга. Сначала в небе плывёт серебряный серп. Потом встаёт дневное светило. Под вечер мы разжигаем очаг. Повтори этот путь на грибах.");
 Label(speech,620,262,461,19,White,false,229);
 if(mira&&friend<3)Button(friend==0?"Расскажи, как помочь":friend==1?"Отдать подсолнух":"Отдать Солнцекат",578,545,468,()=>{if(s.Mira>0){int k=s.Mira==1?2:7;if(bag.Fruit[k]<1){Say("Нужен плод • "+Book.Plants[k].Name);return;}bag.Fruit[k]--;bag.Gold+=k==2?24:68;s.Flowers+=6;Say("Мира украсила сад и заплатила за плод");}s.Mira++;SaveNow();},true);
 else if(!mira&&s.Song&&!s.Reward)Button("Отдать Лунный хор",578,545,468,()=>{if(bag.Fruit[6]==0){Say("Нужен плод Лунного хора");return;}bag.Fruit[6]--;s.Fern=3;s.Reward=true;bag.Gold+=50;bag.Seeds[7]+=2;s.Flowers+=12;Say("Награда   •   50 монет и два семени Солнцеката");SaveNow();},true);
 else Button("До встречи",630,546,357,Dismiss,true);
 }
 Label(ttl>0?note:page=="build"?"Перенос бесплатный. Для отмены нажми Esc.":"",338,651,769,17,Gold,true);
 return true;
 }
}
