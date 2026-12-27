using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
partial class Game {
 const int Gold=0xffdb8d,White=0xfff1d5,Ink=0x281e31,Trim=0xbe9061,Mint=0xa9e9cb;
 List<KeyValuePair<Rectangle,Action>> buttons=new List<KeyValuePair<Rectangle,Action>>();
 Dictionary<int,Font> fonts=new Dictionary<int,Font>();
 void Label(string str,double x,double y,int width,int size=18,int col=White,bool center=false,int height=0){
 if(!fonts.ContainsKey(size))fonts[size]=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel);
 using(var b=new SolidBrush(RGB(col)))using(var fmt=new StringFormat{Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter}){
 g.DrawString(str,fonts[size],b,new RectangleF((float)x,(float)y,width,height==0?size*1.6f:height),fmt);}
 }
 void Panel(int x,int y,int w,int h,int r=16,int c=Ink,int border=Trim,int alpha=235){
 using(var p=new GraphicsPath()){
 int d=r*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();
 using(var b=new SolidBrush(RGB(c,alpha)))g.FillPath(b,p);using(var pen=new Pen(RGB(border),2))g.DrawPath(pen,p);}
 }
 void Hit(int x,int y,int w,int h,Action a1){buttons.Add(new KeyValuePair<Rectangle,Action>(new Rectangle(x,y,w,h),a1));}
 void Button(string str,int x,int y,int w,Action a1,bool bright=false){
 Panel(x,y,w,42,14,bright?0xf1cd89:0x493545,bright?0xffe7ac:0x976b54);
 Label(str,x,y,w,17,bright?Ink:White,true,42);Hit(x,y,w,42,a1);
 }
 void DrawHudBase(){
 Panel(25,24,294,87,31);Oval(Trim,70,67,76,76);Oval(0x56404b,70,67,71,71);Stamp(301,portrait,35,32,71,71);
 Panel(344,28,119,46,21);Oval(0xefad4e,369,51,26,26);Oval(0xffdb79,369,51,18,18);Label(s.Bag.Gold.ToString(),392,35,68,19);
 Button("Карта  M",1009,25,120,()=>Menu("map"));Button("Журнал  J",1138,25,139,()=>Menu("journal"));Button("Меню",1286,25,124,()=>Menu("pause"));
 Panel(1075,82,335,109,17,0xffe6ba,0x8b624e,241);
 Label("✦   "+Expansion.Title(s),1092,91,310,20,0x683843);Label(Expansion.Goal(s),1093,122,298,16,Ink,false,59);
 Hit(1075,82,335,109,()=>Menu("journal"));
 if(!s.Forest&&s.Token>0)Button("Роса  × "+s.Token,25,672,165,UseDew,true);
 if(!s.Forest)Button("Стройка   B",25,733,165,()=>Menu("build"));
 if(s.Stage==6){Button("Путь  •  "+s.Shards+" / 5",25,131,183,()=>Menu("guide"));}
 Button("Редкие   R",1238,733,171,()=>Menu("rare"),s.Slot==8);
 if(s.Slot==8)Sprite(CropIcon(s.Special),1190,779,63);
 Panel(383,705,674,92,31);
 for(int i=0;i<8;i++){
 int k=i,x=433+i*82;bool active=s.Slot==i;
 Panel(x-36,715,72,72,22,active?0x886043:0x4a3540,active?Gold:0x755156);
 if(active)Glow(x,749,49,0xffc072,130);
 if(i==7){Label("I",x-26,724,52,32,Gold,true);Label("Вещи",x-30,761,60,13,White,true);}
 else Sprite(i==0?15:i==6?16:8+i,x,776,55);
 Label((i+1).ToString(),x-30,715,18,14);
 if(i>0&&i<6){Oval(Ink,x+22,773,24,22);Label(s.Bag.Seeds[i-1].ToString(),x+7,761,30,14,Gold,true);}
 Hit(x-37,714,74,77,()=>SelectSlot(k));
 }
 Panel(423,649,594,43,20,Ink,Trim,216);
 }
 void Hud(){
 DrawHudTiles();
 Label("День "+(1+(int)(s.Clock/24))+"   ·   "+((int)s.Hour).ToString("00")+":"+((int)(s.Hour%1*60)).ToString("00"),122,32,190,20,Gold);
 Line(0x665465,131,81,284,81,19);Line(0x26877b,131,81,131+1.53*s.Energy,81,17);
 Label(((int)s.Energy)+" / 100",120,67,177,15,White,true);
 int id=hover>=0?hover:Island.Nearest(s.X,s.Y);
 string msg="";
 if(ttl>0)msg=note;
 else if(id>=0){
 if(s.Forest)msg=s.Realm>1?Atlas.Labels[s.Realm][id]:Island.ForestLabels[id];
 else if(id==Island.Mira)msg="Мира  ·  поговорить";
 else if(id>=13)msg=Expansion.Plans[Array.IndexOf(s.Sites,id-13)];
 else if(id>=8){msg=Island.Names[id-8];if(id>=11)msg+=s.Pets[id-11].Gifts>0?"  ·  забрать шерсть":"  ·  угостить плодом";}
 else{var b=s.Beds[id];msg=b.Kind<0?"Свободная грядка  ·  семена [2–6]":Book.Plants[b.Kind].Name+"  ·  "+(b.Ripe?"собрать":!b.Water?"нужна лейка [1]":(int)(100*b.Age/Book.Plants[b.Kind].Time)+" %");}
 msg=(hover>=0?"ЛКМ":"["+((Keys)s.Bind[4])+"]")+"   "+msg;}
 else msg="ЛКМ   Идти к цели      •      Пробел   Действие";
 Label(msg,433,649,574,17,White,true,43);
 }
 void Overlay(){
 using(var b=new SolidBrush(RGB(0x141126,135)))g.FillRectangle(b,0,0,1440,810);
 if(WorldMenu()||ExpansionMenu())return;
 bool small=page=="intro"||page=="home"||page=="win";
 int y=small?370:96;
 Panel(297,y,846,small?343:625,32,Ink,Trim,249);
 if(small){
 string title=page=="intro"?"Осколки Великого Древа":page=="home"?"У камина":"Первый осколок   •   Созвучие";
 if(page=="intro")Resident(Lior,407,548,130,true);else Sprite(page=="home"?0:17,407,548,140);
 Label(title,505,409,600,30,Gold);
 Label(page=="intro"?"Я Лиор, хранитель острова. Тебе достался сад у старой арки. Когда Древо раскололось, его корни уснули. Давай разбудим их! Выбери семена внизу и щёлкни по грядке.":page=="home"?"Поспать до семи утра? Силы восстановятся, а политые растения продолжат расти.":"Слышишь, как гудят корни? Два разных растения вернули саду голос. Арка зажглась, на склоне распустились цветы. Коснись арки ещё раз, чтобы войти в Грибной лес.",505,464,582,19,White,false,128);
 Label(page=="intro"?"Ходьба — WASD или стрелки. Щелчок — подойти и действовать.":page=="home"?"Esc   Вернуться в сад":"Награда   +35 монет   •   1 из 5",339,593,762,16,Mint,true);
 Button(page=="intro"?"Войти в сад":page=="home"?"Спать до утра":"В сад",568,642,304,()=>{if(page=="home"){Garden.Rest(s);SaveNow();}Dismiss();},true);return;
 }
 Label(page=="bag"?"Рюкзак":page=="shop"?"Лавка Миры":page=="map"?Atlas.Names[s.Realm]:page=="journal"?"Дневник хранителя":"Игра на паузе",344,123,634,31,Gold);
 Button("Esc   Закрыть",935,129,166,Dismiss);
 if(page=="shop"||page=="bag"){
 bool buy=page=="shop";
 Label("Монеты   "+s.Bag.Gold+"      •      Шерсть   "+s.Bag.Wool+"      •      Плодов собрано   "+s.Harvest,346,185,752,18,Mint);
 for(int i=0;i<5;i++){int k=i,yy=239+i*70;var p=Book.Plants[i];Sprite(9+i,377,yy+49,56);
 Label(p.Name,419,yy-5,305,19);Label("Семена "+s.Bag.Seeds[i]+"    Плоды "+s.Bag.Fruit[i],419,yy+22,307,15,Gold);
 if(buy){
 Button("Семя   −"+p.Buy,711,yy,161,()=>{if(!s.Bag.Trade(k,false))Say("Не хватает монет");});
 Button("Плод   +"+p.Price,884,yy,208,()=>{if(!s.Bag.Trade(k,true))Say("В рюкзаке нет плода");},true);
 }else Label(p.Note,708,yy-7,388,16,White,false,58);
 }
 if(buy){Button("Мира",878,602,180,()=>Menu("mira"),true);Button("Продать шерсть  +18",346,602,243,()=>{if(s.Bag.Wool>0){s.Bag.Wool--;s.Bag.Gold+=18;}else Say("Сначала забери шерсть у Зефира");});
 Button("Семена в подарок",608,602,253,()=>{if(s.Bag.Seeds.Take(5).Sum()==0){s.Bag.Seeds[1]+=2;Say("Мира подарила две морковки");}else Say("Мира поможет, когда семена закончатся");});}
 else {Button("Редкие   R",921,585,161,()=>Menu("rare"));} if(!buy)for(int i=0;i<2;i++)Label(Book.Pets[i]+"   "+(s.Pets[i].Home?"Сытость "+(int)s.Pets[i].Joy+" %":"Ждёт угощения")+"   ·   "+Book.Habits[i],346,588+i*34,752,17,Mint);
 Label(ttl>0?note:buy?"Мира   •   «Подсолнечник поёт, когда рядом другие культуры»":"Лейка наполняется сама. Вода не закончится.",347,659,746,16,Gold);
 }else if(page=="journal"){
 Label("Осколки   "+s.Shards+" / 5     •     "+Expansion.Title(s),345,189,748,23,Mint);
 Label(Expansion.Goal(s),345,227,755,18);
 for(int i=0;i<6;i++){int row=293+i*45;Label(Book.Axes[i],345,row,198,17);
 for(int j=0;j<2;j++){int x=547+j*277;var v=(j==0?s.West:s.East)[i];Line(0x584357,x,row+14,x+191,row+14,12);Line(j==0?0x91d8bf:0xc6acfd,x,row+14,x+v*1.91,row+14,10);Label(((int)v).ToString(),x+207,row,45,16);}}
 Label("Западные грядки",543,262,230,15,Mint);Label("Восточные грядки",819,262,240,15,Gold);
 Label("Нева   "+s.Fern+" / 3      •      Мира   "+s.Mira+" / 3      •      Мира ждёт у лавки",348,661,756,16,Gold);
 Label("Луна выше 35 зовёт ночных мотыльков и даёт +2 монеты за сбор ночью. Тепло выше 44 привлекает бабочек. Облака выше 26 поднимают островки и ускоряют добычу шерсти. Свойства культур — в рюкзаке [I].",345,557,747,17,White,false,100);
 }else if(page=="map"){
 if(s.Forest){RealmMap();return;}
 g.DrawImage(land,345,198,750,422);
 for(int i=8;i<13;i++){var p=Island.Spots[i];int x=345+(int)(p.X*.52),v=198+(int)(p.Y*.52);
 Sprite(new[]{0,1,2,6,7}[i-8],x,v,i<11?90:50);Label(Island.Names[i-8].Split(' ')[0],x-62,v,124,17,Ink,true);}
 Oval(Gold,345+s.X*.52,198+s.Y*.52,21,21);Oval(Ink,345+s.X*.52,198+s.Y*.52,11,11);
 Label("Золотое кольцо — ты.   •   Арка на востоке   •   Сад к югу от тропы",345,645,750,17,Gold,true);
 }else{
 Label("Окно   •   размер ограничен рабочей областью экрана",351,198,754,18);
 for(int i=0;i<4;i++){int k=i;Button(sizes[i].Width+" × "+sizes[i].Height,349+i*188,241,174,()=>{s.Size=k;s.Full=false;ApplySize();},!s.Full&&s.Size==i);}
 Button("Полный экран   F11",349,301,310,()=>{s.Full=!s.Full;ApplySize();},s.Full);
 Button(s.Fast?"Быстрый шаг":"Обычный шаг",674,301,256,()=>s.Fast=!s.Fast);
 Label(bind<0?"Управление   •   нажми на клавишу для замены":"Нажми свободную букву A–Z, кроме I, J, M, O. Отмена — Esc",350,372,747,18,Mint);
 for(int i=0;i<5;i++){int k=i;Button(new[]{"Вверх","Влево","Вниз","Вправо","Действие"}[i]+"   "+(Keys)s.Bind[i],349+i*151,420,141,()=>bind=k,bind==k);}
 Label("F3   FPS     1   Лейка      2–6   Семена      7   Корзина      8 / I   Рюкзак      J   Дневник",349,486,760,17);
 Label("ЛКМ   Подойти и действовать      ПКМ   Отмена      Пробел   Действие",349,523,761,17);
 Button("Продолжить",349,588,217,Dismiss,true);Button("Сохранить",580,588,205,()=>{if(SaveNow())Say("Прогресс сохранён");});Button("Сохранить и выйти",799,588,287,Close);
 Label(ttl>0?note:"Автосохранение каждые 25 секунд игры",349,653,752,16,Gold);
 }
 }
 void PaintScene(){
 long begin=measuring?System.Diagnostics.Stopwatch.GetTimestamp():0;
 buttons.Clear();Scene();
 if(measuring){long now=System.Diagnostics.Stopwatch.GetTimestamp();sceneTicks+=now-begin;begin=now;paintCount++;}
 if(placing>=0){Placement();return;}Hud();if(showFps&&page==""){Panel(481,28,100,42);Label(fpsText,481,28,100,17,Mint,true,42);}if(page!=""){buttons.Clear();Overlay();}
 if(measuring)hudTicks+=System.Diagnostics.Stopwatch.GetTimestamp()-begin;
 }
}
