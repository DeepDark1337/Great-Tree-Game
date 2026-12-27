using System;
using System.Linq;
using System.Drawing;
partial class Game {
 void Nursery(int i){
 if(i==8){s.Bottle=true;Say("Фляга наполнена • отнеси воду к грядке на западе");return;}
 if(i==10){
 if(!s.Root){Say("Пчёлам нужна цветущая грибница");return;}
 if(s.Clock<s.NextBloom){Say("Пчёлы вернутся через "+Math.Ceiling(s.NextBloom-s.Clock)+" ч.");return;}
 s.NextBloom=s.Clock+4;s.Token++;Say("Медовая роса +1 • ускоряет весь сад на ферме");return;}
 if(!s.Reward){Say("Сначала помоги Неве вернуть голос леса");return;}
 if(!s.Root){
 if(s.Spore<1){Say("Собери споры у синего гриба над прудом");return;}
 if(!s.Bottle){Say("Набери воду в пруду у водопада");return;}
 s.Spore--;s.Bottle=false;s.Root=true;s.Token++;Menu("fragment");return;}
 if(s.Spore>0&&s.Bottle){s.Spore--;s.Bottle=false;s.Bag.Seeds[5]+=2;s.Bag.Fruit[5]++;Say("Лесной питомник • гриб +1, семена +2");}
 else Say("Нужны споры и фляга воды из пруда");
 }
 void UseDew(){
 if(!s.Beds.Any(b=>b.Water&&!b.Ripe)){Say("Сначала посади и полей ростки");return;}
 if(s.Token<1)return;
 foreach(var bed in s.Beds)if(bed.Water&&!bed.Ripe)bed.Age+=16;
 s.Token--;Say("Медовая роса ускорила рост на всех грядках");SaveNow();
 }
 void EnterRealm(int id){
 if(id==1){Travel(true);return;}
 if(id>s.Shards||id==5&&!s.Keeper)return;
 hero.Stop();Menu("");s.Forest=true;s.Realm=id;Point p=Atlas.Spawn[id];s.X=p.X;s.Y=p.Y;
 Say(Atlas.Names[id]);SaveNow();
 }
 void GiveSeed(int kind){
 if(s.Bag.Seeds[kind]==0&&s.Bag.Fruit[kind]==0&&!s.Beds.Any(b=>b.Kind==kind)){
 s.Bag.Seeds[kind]+=2;Say(Book.Plants[kind].Name+" • семена +2");}
 else Say("Семена и плоды • R, затем «Семена миров»");
 }
 void RealmAct(int i){
 if(i==0){Travel(false);return;}
 switch(s.Realm){
 case 2:
 if(i==4){Menu("lore");if(s.Thaw&&s.SpringDay!=(int)(s.Clock/24)){s.SpringDay=(int)(s.Clock/24);s.Energy=100;Say("Купание • силы восстановлены");}break;}
 if(s.Thaw){GiveSeed(8);break;}
 s.Fires[i-1]=(s.Fires[i-1]+1)%4;
 if(s.Fires.SequenceEqual(Atlas.Heat)){s.Thaw=true;s.Bag.Seeds[8]+=3;Menu("fragment");}
 else Say("Мощность "+s.Fires[i-1]+" из 3 • отметки над печью показывают цель");
 break;
 case 3:
 if(i==4){Menu("lore");if(s.Air&&s.PostDay!=(int)(s.Clock/24)){s.PostDay=(int)(s.Clock/24);s.Bag.Wool++;s.Bag.Seeds[3]++;Say("Почта • шерсть и семечко тыквы");}break;}
 if(s.Air){GiveSeed(9);break;}
 if(i==1){
 if(s.Mail==0){s.Mail=1;Say("Письмо получено • к флюгеру на среднем острове");}
 else if(s.Mail==2&&s.Wind==0){s.Air=true;s.Bag.Seeds[9]+=3;Menu("fragment");}
 else Say("Проверь ветер у мельницы");}
 if(i==2){s.Wind=1-s.Wind;Say(s.Wind==1?"Ветер на восток • к колоколу":"Ветер на запад • к причалу");}
 if(i==3){if(s.Mail==1&&s.Wind==1){s.Mail=2;Say("Ответ получен! Смени ветер и вернись на причал");}
 else Say("Нужно письмо и восточный ветер");}
 break;
 case 4:
 if(i==4){
 if(s.Keeper){Menu("ending");break;}
 if(!s.Glow){Menu("lore");break;}
 if(!Atlas.Fruits(s)){Say("Нужны плоды трёх миров • смотри «Путь»");break;}
 for(int k=8;k<=10;k++)s.Bag.Fruit[k]--;
 s.Keeper=true;s.Bag.Gold+=120;s.LightShow=6;Menu("ending");break;}
 if(s.Glow){GiveSeed(10);break;}
 s.Lights^=new[]{0,3,7,6}[i];
 if(s.Lights==7){s.Glow=true;s.Bag.Seeds[10]+=3;Menu("fragment");}
 else Say("Фонарь меняет свой свет и свет соседей");
 break;
 case 5:
 int day=(int)(s.Clock/24);
 if(i==4){s.Secret++;if(s.Secret==3){s.Bag.Seeds[11]+=2;Say("Тайник светлячков • семена звёздной яблони");}
 else Say(s.Secret<3?"Кто-то стучит в ответ…":"В тайнике остались золотые лепестки");break;}
 if(i==1){s.Garlands=(s.Garlands+1)%3;Say("Цвет фонарей изменится и дома");break;}
 if(i==3){Menu("lore");break;}
 if(s.Festival==day){Say("Следующий праздник начнётся завтра");break;}
 int crop=day%2==0?0:2;
 if(s.Bag.Fruit[crop]==0){Say("Принеси на сцену • "+Book.Plants[crop].Name);break;}
 s.Bag.Fruit[crop]--;s.Bag.Seeds[11]++;s.Bag.Gold+=45;s.Festival=day;s.LightShow=6;Say("Фестиваль начался! Семечко яблони и 45 монет");break;
 }
 SaveNow();
 }
}
