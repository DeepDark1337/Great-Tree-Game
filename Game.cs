using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.IO;
partial class Game:Form {
 Save s;Stopwatch watch=Stopwatch.StartNew();
 double t,last,auto,ttl;int target=-1,hover=-1,bind=-1,approach=-1;
 string page="",note="";
 HashSet<Keys> down=new HashSet<Keys>();Queue<Point> path=new Queue<Point>();
 static Size[] sizes={new Size(1280,720),new Size(960,540),new Size(1600,900),new Size(1920,1080)};
 float ScaleGame{get{return Math.Min(ClientSize.Width/1440f,ClientSize.Height/810f);}}
 public Game(Save state){
 s=state;Island.World=s;BedsView.RestorePosition(s);Island.RestoreResidentSpace(s);Text="Осколки Великого Древа   •   Ласточкина высота";SetStyle(ControlStyles.Opaque|ControlStyles.AllPaintingInWmPaint,true);BackColor=Color.Black;StartPosition=FormStartPosition.CenterScreen;MinimumSize=new Size(800,490);
 Disposed+=(sender,args)=>DropCanvas();
 LoadArt();ApplySize();page=s.Intro?"intro":"";
 Shown+=(a,b)=>{if(!Environment.GetCommandLineArgs().Contains("--test"))StartFrames();};
 Disposed+=(a,b)=>StopFrames();
 Deactivate+=(a,b)=>{down.Clear();if(page=="")Menu("pause");};
 FormClosing+=(a,b)=>{if(!SaveNow()&&MessageBox.Show("Не удалось записать прогресс. Всё равно выйти?","Сохранение",MessageBoxButtons.YesNo)!=DialogResult.Yes)b.Cancel=true;};
 }
 void ApplySize(){
 WindowState=FormWindowState.Normal;FormBorderStyle=s.Full?FormBorderStyle.None:FormBorderStyle.Sizable;
 if(s.Full){Bounds=Screen.FromControl(this).Bounds;}else{
 var r=Screen.FromControl(this).WorkingArea;var d=sizes[s.Size];float f=Math.Min(1,Math.Min((r.Width-24f)/d.Width,(r.Height-56f)/d.Height));ClientSize=new Size((int)(d.Width*f),(int)(d.Height*f));CenterToScreen();}
 }
 bool SaveNow(){try{Storage.Write(s);auto=0;return true;}catch(Exception ex){Say("Ошибка сохранения • "+ex.Message);return false;}}
 void Say(string msg){note=msg;ttl=3.2;}
 void CancelRoute(){path.Clear();target=-1;approach=-1;}
 new void Menu(string p){placing=-1;page=p;buttons.Clear();if(page!="")ttl=0;nextFrame=watch.Elapsed.TotalSeconds;ResetFps();bind=-1;CancelRoute();down.Clear();hover=-1;}
 void Dismiss(){if(page=="intro"){s.Intro=false;SaveNow();}Menu("");}
 bool Held(int i,Keys k){return down.Contains((Keys)s.Bind[i])||down.Contains(k);}
 void UpdateGame(double dt){
 t+=dt;ttl-=dt;
 if(page!=""||placing>=0)return;
 auto+=dt;if(auto>25)SaveNow();
 Garden.Tick(s,dt);
 AdvanceAnimals(dt);
 AdvanceResidents(dt);
 double dx=(Held(3,Keys.Right)?1:0)-(Held(1,Keys.Left)?1:0),dy=(Held(2,Keys.Down)?1:0)-(Held(0,Keys.Up)?1:0);
 if(dx!=0||dy!=0)CancelRoute();
 double speed=(s.Fast?370:252)*dt;
 double oldX=s.X,oldY=s.Y;
 if(path.Count>0){Point p=path.Peek();dx=p.X-s.X;dy=p.Y-s.Y;}
 if(s.Realm==3&&dx!=0&&((s.X>327&&s.X<521)||(s.X>900&&s.X<1100)))speed*=((dx>0)==(s.Wind==1))?1.35:.75;
 if(path.Count>0)speed=Math.Min(speed,Math.Sqrt(dx*dx+dy*dy));
 double len=Math.Sqrt(dx*dx+dy*dy);
 if(len>0){
 dx*=speed/len;dy*=speed/len;
 if(Island.Free(s.X+dx,s.Y+dy)){s.X+=dx;s.Y+=dy;}
 else if(path.Count>0)CancelRoute();
 else{if(dx!=0&&Island.Free(s.X+dx,s.Y)){s.X+=dx;}if(dy!=0&&Island.Free(s.X,s.Y+dy)){s.Y+=dy;}}
 }
 hero.Tick(dt,s.X-oldX,s.Y-oldY);
 if(path.Count>0&&Island.Dist(s.X,s.Y,path.Peek())<.5)path.Dequeue();
 if(path.Count==0&&target>=0){int i=target;target=-1;Act(i);approach=-1;}
 }
 void Act(int i){
 Point dest=approach>=0?approachSpot:i<0?Point.Empty:Island.Spots[i];
 if(i<0||Island.Dist(s.X,s.Y,dest)>116){Say("Подойди ближе или щёлкни по объекту");return;}
 if(s.Realm>1){RealmAct(i);return;}
 if(s.Forest){ForestAct(i);return;}
 if(i==Island.Mira){Menu("mira");return;}
 if(i>=13){int plan=Array.IndexOf(s.Sites,i-13);if(plan>=0)Menu(plan==1?"mix":"build");return;}
 int before=s.Stage;
 if(i<8){
 var bed=s.Beds[i];int kind=bed.Kind;bool watered=bed.Water;
 Say(Garden.Use(s,i));
 if(bed!=s.Beds[i])hero.Start(Gesture.Gather,dest,s.X);
 else if(kind<0&&bed.Kind>=0)hero.Start(Gesture.Plant,dest,s.X);
 else if(!watered&&bed.Water)hero.Start(Gesture.Pour,dest,s.X);
 }else if(i==8)Menu("home");
 else if(i==9)Menu("shop");
 else if(i==10){
 if(s.Stage==5){s.Stage=6;s.LightShow=6;s.Bag.Gold+=35;Menu("win");}
 else if(s.Stage==6){if(s.Root)Menu("routes");else Travel(true);}
 else Say("Арка спит. "+Book.Hints[s.Stage]);}
 else {
 int id=i-11;int fruit=s.Bag.Fruit.Sum(),gifts=s.Pets[id].Gifts;
 Say(Garden.Feed(s,id));
 if(fruit>s.Bag.Fruit.Sum())hero.Start(Gesture.Offer,PetLocation(id),s.X,id);
 else if(gifts>0)hero.Start(Gesture.Reach,dest,s.X,id);
 }
 Garden.Story(s);if(s.Stage!=before)SaveNow();
 }
 int PickWorld(int x,int y){if(s.Forest)return Island.Pick(x,y);
 for(int i=0;i<2;i++){var pet=s.Pets[i];if(pet.Home&&Math.Abs(pet.X-x)<30&&Math.Abs(pet.Y-y-28)<31&&Island.Pick(x,y)<0)return 11+i;}
 return Island.Pick(x,y);
 }
 Point approachSpot;
 Point PetLocation(int id){return new Point((int)motion[id].X,(int)motion[id].Y);}
 void Go(int x,int y){
 approach=-1;
 target=PickWorld(x,y);
 Point dest=target<0?new Point(x,y):Island.Spots[target];
 if(!s.Forest&&target>=11&&target<=12&&Island.Pick(x,y)<0){
  approach=target-11;dest=approachSpot=PetLocation(approach);
 }
 path=Island.Route(s.X,s.Y,dest,target>=0);
 }
 Point MouseWorld(MouseEventArgs e){float f=ScaleGame;return new Point((int)((e.X-ClientSize.Width/2)/f+720),(int)((e.Y-ClientSize.Height/2)/f+405));}
 protected override void OnMouseMove(MouseEventArgs e){
 var p=MouseWorld(e);hover=page==""?PickWorld(p.X,p.Y):-1;
 Cursor=hover>=0||buttons.Any(b=>b.Key.Contains(p))?Cursors.Hand:Cursors.Default;
 }
 protected override void OnMouseDown(MouseEventArgs e){
 if(e.Button==MouseButtons.Right){placing=-1;if(page!="")Dismiss();else CancelRoute();return;}
 Point p=MouseWorld(e);if(placing>=0){PlaceAt(p);return;}foreach(var b in buttons.AsEnumerable().Reverse())if(b.Key.Contains(p)){b.Value();return;}
 if(page=="")Go(p.X,p.Y);
 }
 protected override bool IsInputKey(Keys k){return true;}
 protected override void OnKeyUp(KeyEventArgs e){down.Remove(e.KeyCode);}
 protected override void OnKeyDown(KeyEventArgs e){
 var k=e.KeyCode;if(!down.Add(k))return;
 if(bind>=0){if(k==Keys.Escape)bind=-1;else if(k>=Keys.A&&k<=Keys.Z&&!new[]{Keys.M,Keys.I,Keys.J,Keys.O,Keys.B,Keys.R}.Contains(k)&&!s.Bind.Contains((int)k)){s.Bind[bind]=(int)k;bind=-1;}return;}
 if(placing>=0){if(k==Keys.Escape)placing=-1;return;}
 if(k==Keys.F3){showFps=!showFps;return;}
 if(k==Keys.F11){s.Full=!s.Full;ApplySize();return;}
 if(k==Keys.Escape){if(page=="")Menu("pause");else Dismiss();return;}
 if((k==Keys.B||k==Keys.R)&&page!="intro"){string dest=k==Keys.R?"rare":"build";if(k==Keys.B&&s.Forest){Say("Строить можно только на ферме");return;}Menu(page==dest?"":dest);return;}
 if(k==Keys.I||k==Keys.J||k==Keys.M||k==Keys.O){if(page=="intro")return;string p=k==Keys.I?"bag":k==Keys.J?"journal":k==Keys.M?"map":"pause";Menu(page==p?"":p);return;}
 if(page!=""){if(k==Keys.Enter||k==Keys.Space)Dismiss();return;}
 if(k>=Keys.D1&&k<=Keys.D8)SelectSlot(k-Keys.D1);
 if((int)k==s.Bind[4]||k==Keys.Space){CancelRoute();Act(Island.Nearest(s.X,s.Y));}
 }
 void SelectSlot(int i){if(i==7){Menu("bag");return;}s.Slot=i;Say(i==0?"Лейка   ·   вода из родника":i==6?"Корзина   ·   сбор урожая":Book.Plants[i-1].Name);}
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [STAThread]static void Main(string[] args){
 SetProcessDPIAware();Application.EnableVisualStyles();
 if(args.Contains("--test")){var testPath=Path.Combine(Path.GetTempPath(),"GroveTest-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(testPath);Environment.CurrentDirectory=testPath;RunTests();return;}
 using(var mutex=new System.Threading.Mutex(true,"GreatTreeShards_01",out unique)){
 if(!unique){MessageBox.Show("Игра уже открыта.");return;}
 try{Application.Run(new Game(Storage.Read()));}catch(Exception e){MessageBox.Show(e.Message,"Осколки Великого Древа");}}
 }
 static bool unique;
}
