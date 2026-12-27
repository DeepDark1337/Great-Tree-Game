using System;
using System.Drawing;
using System.Linq;
partial class Game {
 void RealmMap(){
 g.DrawImage(s.Realm==1?forest:worlds[s.Realm],345,198,750,422);
 for(int i=0;i<Island.Spots.Length;i++){
 var p=Island.Spots[i];int x=345+(int)(p.X*.52),v=198+(int)(p.Y*.52);
 string label=Atlas.Labels[s.Realm][i].Split(' ')[0];
 if(i==0)label="Арка";
 NamePlate(label,x,v-21);}
 Oval(Gold,345+s.X*.52,198+s.Y*.52,21,21);Oval(Ink,345+s.X*.52,198+s.Y*.52,12,12);
 Label("Ты отмечен кольцом. Западная арка ведёт на ферму.",345,636,750,17,Gold,true);
 }
 bool WorldMenu(){
 bool route=page=="routes",guide=page=="guide",seeds=page=="worldseeds";
 if(!route&&!guide&&!seeds&&page!="fragment"&&page!="ending"&&page!="lore")return false;
 if(!route&&!guide&&!seeds){
 bool end=page=="ending",story=page=="lore";
 string title=end?"Хранитель мира":story?Atlas.Names[s.Realm]:"Осколок "+s.Shards+" из 5";
 string line=end?"Древо раскололось, когда мы стали забирать всё тепло, свет и воду ради одного сада. Теперь корни снова питают все земли. У арки открылся Остров фонарей. Вечером там ждут гостей.":story?Atlas.Lore[s.Realm]:Atlas.Fragments[s.Realm];
 Panel(296,381,848,337,30,Ink,Trim,246);if(story)Resident(localResident[s.Realm],414,588,s.Realm==3?136:161,true);
 else Sprite(end?36:17,415,592,161);
 Label(title,531,413,579,30,Gold);Label(line,530,471,552,19,White,false,146);
 if(ttl>0)Label(note,315,594,811,16,Mint,true);Button("Продолжить",582,641,297,Dismiss,true);return true;}
 Panel(297,96,846,625,32,Ink,Trim,249);Label(route?"Куда отправимся?":guide?"Путь хранителя":"Семена миров",344,123,559,30,Gold);
 Button("Закрыть",934,127,165,Dismiss);
 if(seeds){
 for(int i=8;i<=11;i++){
 int k=i,y=207+(i-8)*108;Sprite(CropIcon(k),384,y+69,74);var p=Book.Plants[i];
 Label(p.Name+"   ·   "+s.Bag.Seeds[i]+" сем.   /   "+s.Bag.Fruit[i]+" пл.",444,y,405,19,Gold);
 Label(p.Note,444,y+28,390,16,White,false,52);
 Button("Посадить",858,y,215,()=>{if(s.Forest||s.Bag.Seeds[k]<1){Say(s.Forest?"Вернись на ферму":"Навести мир, где растёт этот вид");return;}s.Special=k;s.Slot=8;Dismiss();Say("Выбери грядку • "+p.Name);},true);
 Button("Продать   +"+p.Price,858,y+47,215,()=>{if(s.Forest){Say("Это доступно на ферме");return;}Say(s.Bag.Trade(k,true)?"Плод продан":"Нет плода");});
 }
 Label(ttl>0?note:"Для Древа оставь по одному плоду первых трёх видов.",339,653,756,17,Mint,true);return true;}
 if(route){
 for(int j=1;j<=5;j++){
 int k=j,y=194+(j-1)*94;
 bool open=j==5?s.Keeper:j<=s.Shards;
 g.DrawImage(j==1?forest:worlds[j],349,y,142,80);
 Label(Atlas.Names[j],517,y+4,387,21,open?Gold:Trim);
 Label(new[]{"","Питомник и пасека","Горячие источники","Почта на ветру","Свет и корни Древа","Праздники хранителя"}[j],517,y+40,385,17);
 if(open)Button("Отправиться",882,y+15,204,()=>EnterRealm(k),true);
 else Label(j==5?"Пробуди Древо":"Осколки   "+s.Shards+" / "+j,884,y+15,203,17,Trim,true,46);
 }
 return true;}
 Label("Осколки   "+s.Shards+" / 5      •      "+Atlas.Names[s.Realm],344,191,746,22,Mint);
 Label(Expansion.Goal(s),344,235,739,18,White,false,61);
 for(int k=0;k<5;k++){int x=363+k*148;
 Sprite(new[]{17,24,33,34,35}[k],x+56,404,82);
 Label(new[]{"Ферма","Лес","Зима","Небо","Деревня"}[k],x-9,411,130,17,White,true);
 Label(s.Shards>k?"Пробуждён":"Спит",x-9,445,130,15,s.Shards>k?Mint:Trim,true);}
 Label("Споры   "+s.Spore+"      •      Фляга   "+(s.Bottle?"полна":"пуста")+"      •      Медовая роса   "+s.Token,349,507,743,17,Gold);
 Label("Плоды для Древа     Лилия   "+s.Bag.Fruit[8]+"      Пуховик   "+s.Bag.Fruit[9]+"      Роза   "+s.Bag.Fruit[10],349,547,755,17,Mint);
 Label("Забери семена повторно у печи, флюгера или фонаря, если закончились.",347,589,769,16);
 Button("Семена миров",350,644,258,()=>Menu("worldseeds"));
 Button("Карта",631,644,207,()=>Menu("map"));Button("Дневник",863,644,216,()=>Menu("journal"));return true;
 }
}
