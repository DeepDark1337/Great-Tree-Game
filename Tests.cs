using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Linq;
partial class Game{
 static void Check(bool ok,string msg){File.AppendAllText("checks.txt",msg+" "+ok+Environment.NewLine);if(!ok)throw new Exception(msg);}
 void Snap(string name){
 using(var b=new Bitmap(ClientSize.Width,ClientSize.Height)){using(var gr=Graphics.FromImage(b))OnPaint(new PaintEventArgs(gr,ClientRectangle));b.Save(name+".png");}
 }
 void Visit(int i){
 bool previous=s.Forest;var p=Island.Spots[i];Go(p.X,p.Y);for(int n=0;n<500&&target>=0;n++){UpdateGame(.03);if(!Island.Free(s.X,s.Y))throw new Exception("collision "+s.Realm+" x "+s.X+" y "+s.Y);}
 Check(previous!=s.Forest||Island.Dist(s.X,s.Y,p)<=116,"route "+i);
 }
 static void RunTests(){
 try{
 Storage.Original=Path.GetFullPath("old.xml");Storage.FileName=Path.GetFullPath("test.xml");File.WriteAllText("checks.txt","");
 var game=new Game(new Save());
 game.Shown+=(o,e)=>game.BeginInvoke(new Action(()=>{try{
  if(Environment.GetCommandLineArgs().Contains("--timing")){game.StartTiming();return;}
  game.PlayTest();}catch(Exception ex){File.AppendAllText("checks.txt",ex.ToString());}game.Close();}));
 Application.Run(game);
 }catch(Exception ex){File.AppendAllText("checks.txt",ex.ToString());}
 }
 void ClickAt(int x,int y){
 using(var b=new Bitmap(ClientSize.Width,ClientSize.Height))using(var gr=Graphics.FromImage(b))OnPaint(new PaintEventArgs(gr,ClientRectangle));
 OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,(int)(ClientSize.Width/2+(x-720)*ScaleGame),(int)(ClientSize.Height/2+(y-405)*ScaleGame),0));
 }
 void PlayTest(){
 if(Environment.GetCommandLineArgs().Contains("--bench")){Benchmark();return;}if(Environment.GetCommandLineArgs().Contains("--visual")){CheckLight();return;}CheckMotion();CheckHero();if(Environment.GetCommandLineArgs().Contains("--hero")){HeroFrames();return;}if(Environment.GetCommandLineArgs().Contains("--pen")){PenFrames();return;}Check(Visible&&Environment.Is64BitProcess,"x64 window");CheckLandmarks();CheckResidents();Snap("intro");ClickAt(721,661);Check(!s.Intro&&page=="","intro button");Snap("start");CheckNightViews();
 OnKeyDown(new KeyEventArgs(Keys.F3));OnKeyUp(new KeyEventArgs(Keys.F3));Check(showFps,"FPS counter on");
 OnKeyDown(new KeyEventArgs(Keys.F3));OnKeyUp(new KeyEventArgs(Keys.F3));Check(!showFps,"FPS counter off");
 RenderWindow();var priorHud=hudTiles[2];var baseLayer=scenery;
 RenderWindow();Check(priorHud==hudTiles[2]&&buttons.Count==hudHits.Length,"reuse HUD and hit targets");
 SelectSlot(3);RenderWindow();Check(priorHud!=hudTiles[2]&&baseLayer==scenery,"slot change keeps scenery");
 SelectSlot(1);ttl=0;
 ClickAt(595,754);Check(s.Slot==2,"toolbar");
 ClickAt(1007,755);Check(page=="bag","bag");Dismiss();
 var demo=new Save();demo.Beds[0].Kind=0;demo.Beds[0].Water=true;demo.Clock=21;
 for(int i=0;i<90;i++)Garden.Tick(demo,.3);
 Check(demo.West[3]>35&&demo.East[3]<35,"local moon");Garden.Use(demo,0);Check(demo.Bag.Gold==27,"dew");
 for(int i=0;i<40;i++)Garden.Tick(demo,.3);Check(demo.West[3]<35,"reversible");
 Check(!demo.Bag.Trade(4,true),"no negative inventory");demo.Bag.Gold=0;Check(!demo.Bag.Trade(3,false),"no debt");
 Check(!Island.Free(300,460)&&!Island.Free(550,315)&&!Island.Free(1000,698)&&!Island.Free(793,478)&&Island.Free(851,478),"collisions");
 OnKeyDown(new KeyEventArgs(Keys.A));UpdateGame(.08);OnKeyUp(new KeyEventArgs(Keys.A));Check(s.X<704,"keyboard");
 int seeds=s.Bag.Seeds[1];SelectSlot(2);Visit(0);Check(s.Stage==1&&hero.Action==Gesture.Plant,"plant");SelectSlot(0);Visit(0);Check(s.Stage==2&&hero.Action==Gesture.Pour,"water");
 Check(s.Bag.Seeds[1]==seeds-1,"quick tool change uses one seed");UpdateGame(.4);Check(hero.Pose==19,"tilt can");Menu("pause");UpdateGame(1);Check(hero.Pose==19,"pause pour");Dismiss();
 UpdateGame(.7);Act(0);Check(hero.Action==Gesture.None,"no gesture on wet bed");
 for(int n=0;n<260;n++)UpdateGame(.1);
 Visit(0);Check(s.Stage==3&&hero.Action==Gesture.Gather,"harvest");Visit(11);Check(s.Stage==4&&hero.Action==Gesture.Offer,"rabbit");Check(s.Harvest==1&&s.Bag.Fruit.Sum()==0,"single harvest and treat");
 for(int i=0;i<8;i++){SelectSlot(1+i%5);Visit(i);SelectSlot(0);Visit(i);Check(s.Beds[i].Water,"water "+i);}
 Check(s.Stage==5,"harmony");for(int n=0;n<210;n++)UpdateGame(.1);ttl=0;Snap("garden");
 Visit(10);Check(s.Stage==6,"awaken");Snap("win");Dismiss();Visit(Island.Mira);Check(page=="mira","talk to Mira outside shop");Snap("Mira");Dismiss();Visit(9);Check(page=="shop","shop");Snap("shop");Dismiss();
 Visit(8);Check(page=="home","home");Garden.Rest(s);Dismiss();Check(s.Beds.All(b=>b.Ripe),"sleep");
 Visit(1);Visit(12);Check(s.Pets[1].Home,"sheep");Visit(3);Check(s.Bag.Trade(3,true)&&s.Bag.Trade(3,false),"trade");
 Check(SaveNow(),"save");SaveNow();var back=Storage.Read();Check(back.Stage==6&&back.X==s.X&&back.Pets[1].Home&&back.Beds[4].Ripe,"reload");
 File.WriteAllText(Storage.FileName,"bad xml");Check(Storage.Read().Version==3,"backup");SaveNow();
 foreach(var z in sizes){ClientSize=z;Snap("screen"+z.Width);ClickAt(1210,47);Check(page=="journal","journal click "+z.Width);Dismiss();}
 s.Full=true;ApplySize();Check(FormBorderStyle==FormBorderStyle.None&&Bounds==Screen.FromControl(this).Bounds,"fullscreen");s.Full=false;ApplySize();
 Menu("journal");Snap("journal");Menu("pause");Snap("pause");
 Dismiss();Visit(10);Check(s.Forest,"portal enter");ttl=0;Snap("forest");CheckNightViews();
 Visit(1);Check(s.Met&&page=="fern","meet herbalist");Snap("fern");Dismiss();
 Visit(2);Check(s.Sequence==0,"wrong note resets");Visit(3);Visit(4);Visit(2);Check(s.Song,"melody");
 Visit(5);Visit(6);Visit(7);Check(s.Pets[2].Home&&s.Pets[3].Home&&hero.Action==Gesture.Reach,"dragon fox");
 SaveNow();var loaded=Storage.Read();Check(loaded.Forest&&loaded.Song&&loaded.Pets[3].Home,"forest reload");
 Visit(0);Check(!s.Forest,"portal return");
 Menu("build");Snap("build");ClickAt(960,380);ClickAt(764,300);Check(s.Sites[1]==0,"workshop placement");
 Menu("build");ClickAt(960,280);ClickAt(939,301);Check(s.Sites[0]==1,"greenhouse");
 int balance=s.Bag.Gold;Expansion.Place(s,0,2);Check(s.Sites[0]==2&&s.Bag.Gold==balance&&Expansion.Covered(s,0),"move free");
 Expansion.Place(s,0,1);Visit(13);Check(page=="mix","walk workshop");Snap("mix");ClickAt(917,298);Check(s.Bag.Seeds[6]==0,"missing fruit");Dismiss();
 Visit(0);Visit(2);Visit(13);ClickAt(930,303);Check(s.Bag.Seeds[6]==2,"cross");Dismiss();
 Menu("rare");Snap("rare");ClickAt(918,369);Check(s.Slot==8&&s.Special==6,"select hybrid");
 Visit(0);SelectSlot(0);Visit(0);Garden.Rest(s);Visit(0);Check(s.Bag.Fruit[6]==1,"hybrid harvest");
 Visit(10);Visit(1);ClickAt(806,564);Check(s.Reward&&s.Fern==3,"quest reward");Dismiss();Visit(0);
 Visit(9);ClickAt(929,621);ClickAt(755,564);Check(s.Mira==1,"Mira story");Dismiss();
 Visit(7);Visit(9);ClickAt(929,621);ClickAt(755,564);Check(s.Mira==2,"Mira sunflower");Dismiss();
 Expansion.Place(s,2,2);Expansion.Place(s,3,3);Check(s.Sites.All(z=>z>=0),"all structures");
 s.Clock=24*Math.Floor(s.Clock/24)+17;ttl=0;Snap("estate");
 var savedHour=s.Clock;
 s.Clock=12;Snap("dayGarden");
 s.Clock=22;Snap("nightGarden");s.Clock=savedHour;
 for(int species=0;species<4;species++){
  for(int pose=0;pose<4;pose++)Check(visitors[species,pose].GetPixel(96,112).A>100,"body anchor "+species+" "+pose);
 }
 Visit(4);SelectSlot(4);Visit(3);SelectSlot(0);Visit(3);Garden.Rest(s);Visit(3);Visit(13);ClickAt(926,404);Check(s.Bag.Seeds[7]==4,"solar hybrid");if(s.Bag.Wool<1){Dismiss();Visit(12);Visit(13);}ClickAt(970,551);Check(s.Can,"watering upgrade");Dismiss();
 Menu("rare");ClickAt(911,466);Visit(1);SelectSlot(2);Visit(0);SelectSlot(0);Visit(1);Check(s.Beds[0].Water&&s.Beds[1].Water,"group irrigation");Garden.Rest(s);Visit(1);Check(s.Bag.Fruit[7]>0,"solar harvest");
 Visit(9);ClickAt(970,618);ClickAt(765,566);Check(s.Mira==3,"Mira finale");Dismiss();
 Visit(10);ttl=0;Snap("restored");ThirdChapter();
 var trial=new Save{Clock=12};trial.Beds[0]=new Bed{Kind=5,Water=true};Garden.Tick(trial,1);Check(trial.Beds[0].Age==0,"dormant day");
 trial.Sites[0]=0;Garden.Tick(trial,1);Check(trial.Beds[0].Age>0,"greenhouse mushroom");
 trial.Sites[0]=-1;trial.Clock=22;trial.Beds[0].Age=0;Garden.Tick(trial,1);Check(trial.Beds[0].Age>0,"night mushroom");
 Check(SaveNow(),"v3 save");var v2=Storage.Read();Check(v2.Can&&v2.Reward&&v2.Mira==3&&v2.Sites.SequenceEqual(s.Sites),"v3 restore");
 var old=new Save{Version=1,Stage=6,Harvest=22};old.Pets=old.Pets.Take(2).ToArray();old.Bag.Seeds=new[]{1,2,3,4,5};old.Bag.Fruit=new int[5];old.Discovered=new bool[5];
 Storage.FileName=Storage.Original;Storage.Write(old);Storage.FileName=Path.GetFullPath("converted.xml");
 var converted=Storage.Read();Check(converted.Version==3&&converted.Stage==6&&converted.Harvest==22&&converted.Pets.Length==4&&converted.Bag.Seeds.Length==12&&converted.Bag.Seeds[4]==5,"v1 migration");
 Storage.FileName=Path.GetFullPath("island-v2.xml");
 old.Version=2;old.Forest=true;old.Fern=3;old.Reward=true;old.Bag.Gold=177;old.Bag.Seeds=new[]{0,0,4,0,1,2,3,4};old.Bag.Fruit=new int[8];old.Pets=new[]{new Pet(),new Pet(),new Pet(),new Pet()};old.Discovered=new bool[8];Storage.Write(old);
 Storage.FileName=Path.GetFullPath("island-v3.xml");
 var upgraded=Storage.Read();Check(upgraded.Version==3&&upgraded.Realm==1&&upgraded.Reward&&upgraded.Bag.Seeds[7]==4&&upgraded.Bag.Gold==177,"v2 migration priority");
 Storage.FileName=Path.GetFullPath("test.xml");
 s=new Save{Intro=false};Island.World=s;Menu("");CheckPetRoute();
 File.AppendAllText("checks.txt","PASS");
 }
}
