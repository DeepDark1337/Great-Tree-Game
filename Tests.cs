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
 var p=Island.Spots[i];Go(p.X,p.Y);for(int n=0;n<500&&target>=0;n++){UpdateGame(.03);if(!Island.Free(s.X,s.Y))throw new Exception("collision");}
 Check(Island.Dist(s.X,s.Y,p)<=116,"route "+i);
 }
 static void RunTests(){
 try{
 Storage.FileName=Path.GetFullPath("test.xml");File.WriteAllText("checks.txt","");
 var game=new Game(new Save());
 game.Shown+=(o,e)=>game.BeginInvoke(new Action(()=>{try{game.PlayTest();}catch(Exception ex){File.AppendAllText("checks.txt",ex.ToString());}game.Close();}));
 Application.Run(game);
 }catch(Exception ex){File.AppendAllText("checks.txt",ex.ToString());}
 }
 void ClickAt(int x,int y){
 using(var b=new Bitmap(ClientSize.Width,ClientSize.Height))using(var gr=Graphics.FromImage(b))OnPaint(new PaintEventArgs(gr,ClientRectangle));
 OnMouseDown(new MouseEventArgs(MouseButtons.Left,1,(int)(ClientSize.Width/2+(x-720)*ScaleGame),(int)(ClientSize.Height/2+(y-405)*ScaleGame),0));
 }
 void PlayTest(){
 timer.Stop();Check(Visible&&Environment.Is64BitProcess,"x64 window");Snap("intro");ClickAt(721,661);Check(!s.Intro&&page=="","intro button");Snap("start");
 ClickAt(595,754);Check(s.Slot==2,"toolbar");
 ClickAt(1007,755);Check(page=="bag","bag");Dismiss();
 var demo=new Save();demo.Beds[0].Kind=0;demo.Beds[0].Water=true;demo.Clock=21;
 for(int i=0;i<90;i++)Garden.Tick(demo,.3);
 Check(demo.West[3]>35&&demo.East[3]<35,"local moon");Garden.Use(demo,0);Check(demo.Bag.Gold==27,"dew");
 for(int i=0;i<40;i++)Garden.Tick(demo,.3);Check(demo.West[3]<35,"reversible");
 Check(!demo.Bag.Trade(4,true),"no negative inventory");demo.Bag.Gold=0;Check(!demo.Bag.Trade(3,false),"no debt");
 Check(!Island.Free(300,460)&&!Island.Free(550,315)&&!Island.Free(1000,698)&&!Island.Free(850,478),"collisions");
 OnKeyDown(new KeyEventArgs(Keys.A));UpdateGame(.08);OnKeyUp(new KeyEventArgs(Keys.A));Check(s.X<704,"keyboard");
 SelectSlot(2);Visit(0);Check(s.Stage==1,"plant");SelectSlot(0);Visit(0);Check(s.Stage==2,"water");
 for(int n=0;n<260;n++)UpdateGame(.1);
 Visit(0);Check(s.Stage==3,"harvest");Visit(11);Check(s.Stage==4,"rabbit");
 for(int i=0;i<8;i++){SelectSlot(1+i%5);Visit(i);SelectSlot(0);Visit(i);Check(s.Beds[i].Water,"water "+i);}
 Check(s.Stage==5,"harmony");for(int n=0;n<210;n++)UpdateGame(.1);ttl=0;Snap("garden");
 Visit(10);Check(s.Stage==6,"awaken");Snap("win");Dismiss();Visit(9);Check(page=="shop","shop");Snap("shop");Dismiss();
 Visit(8);Check(page=="home","home");Garden.Rest(s);Dismiss();Check(s.Beds.All(b=>b.Ripe),"sleep");
 Visit(1);Visit(12);Check(s.Pets[1].Home,"sheep");Visit(3);Check(s.Bag.Trade(3,true)&&s.Bag.Trade(3,false),"trade");
 Check(SaveNow(),"save");SaveNow();var back=Storage.Read();Check(back.Stage==6&&back.X==s.X&&back.Pets[1].Home&&back.Beds[4].Ripe,"reload");
 File.WriteAllText(Storage.FileName,"bad xml");Check(Storage.Read().Version==1,"backup");SaveNow();
 foreach(var z in sizes){ClientSize=z;Snap("screen"+z.Width);ClickAt(1210,47);Check(page=="journal","journal click "+z.Width);Dismiss();}
 s.Full=true;ApplySize();Check(FormBorderStyle==FormBorderStyle.None&&Bounds==Screen.FromControl(this).Bounds,"fullscreen");s.Full=false;ApplySize();
 Menu("journal");Snap("journal");Menu("pause");Snap("pause");
 File.AppendAllText("checks.txt","PASS");
 }
}

