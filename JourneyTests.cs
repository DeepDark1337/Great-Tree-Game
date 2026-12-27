using System;
using System.Linq;
using System.IO;
partial class Game {
 void Portal(int id){
 Visit(10);Check(page=="routes","routes "+id);
 if(id==2)Snap("arch");
 ClickAt(975,226+(id-1)*94);Check(s.Realm==id,"travel "+id);CheckTargets();CheckNightViews();
 }
 void CheckTargets(){
 foreach(var size in sizes){ClientSize=size;for(int i=0;i<Island.Spots.Length;i++){
 var spot=Island.Spots[i];hover=PickWorld(spot.X,spot.Y);if(hover!=i)throw new Exception("pick "+i+" got "+hover);
 }
 hover=0;Snap("scene"+s.Realm+"-"+size.Width);}
 hover=-1;ClientSize=sizes[0];Check(true,"target centers and sizes "+s.Realm);
 }
 // Render through the regular game view. Keep the current day for festivals
 // and restore the simulation before the next interaction or autosave.
 void Postcard(string file,double hour){
  var size=ClientSize;double clock=s.Clock,notice=ttl;int focus=hover;
  try{
   Check(page=="","unobstructed "+file);
   ClientSize=sizes[0];ttl=0;hover=-1;
   s.Clock=Math.Floor(clock/24)*24+hour;
   Snap(file);
  }finally{ClientSize=size;s.Clock=clock;ttl=notice;hover=focus;}
 }
 void CheckWindTip(){
  var p=Island.Spots[2];
  Check(PickWorld(p.X+(s.Wind==1?69:-69),p.Y-64)==2,"windsock tip "+s.Wind);
 }
 void ThirdChapter(){
 CheckTargets();
 Visit(8);Check(s.Bottle,"spring");Visit(9);Check(s.Shards==2,"forest fragment");Dismiss();Visit(10);Check(s.Token==2,"apiary");Visit(0);
 Portal(2);Visit(4);Check(page=="lore","owl");Dismiss();Visit(1);Visit(1);Visit(2);Visit(3);Visit(3);ttl=0;Snap("snow");Postcard("Winter",17.9);Visit(3);Check(s.Thaw,"thaw");Dismiss();Visit(4);Check(s.SpringDay>=0,"hot spring");Dismiss();Visit(0);
 Portal(3);CheckWindTip();Check(!Island.Free(417,350)&&Island.Free(417,400),"bridge edges");Visit(1);Visit(2);Check(s.Mail==1&&s.Wind==1,"east mail");CheckWindTip();ttl=0;Snap("sky");Postcard("Sky",14);Visit(3);Check(s.Mail==2,"letter");Visit(2);Visit(1);Check(s.Air,"return mail");Dismiss();Visit(4);Check(s.PostDay>=0,"air parcel");Dismiss();Visit(0);
 Portal(4);Check(Enumerable.Range(1,3).All(i=>PickWorld(Island.Spots[i].X,Island.Spots[i].Y-98)==i),"lamp caps");ttl=0;Snap("town");Visit(1);Visit(3);Check(s.Glow&&s.Shards==5,"village lights");Dismiss();Postcard("Fairies",18.1);Visit(4);Check(!s.Keeper,"fruit required");Visit(0);
 for(int i=0;i<3;i++){if(s.Beds[i].Kind!=-1){Garden.Rest(s);Visit(i);}Menu("worldseeds");ClickAt(932,221+i*108);Check(s.Special==8+i,"world seed");Visit(i);SelectSlot(0);Visit(i);}
 Garden.Rest(s);for(int i=0;i<3;i++)Visit(i);
 Check(Atlas.Fruits(s),"world harvest");Portal(4);Visit(4);Check(s.Keeper,"ending");Snap("ending");Dismiss();ttl=0;Snap("tree");Visit(0);
 Portal(5);Visit(1);Check(s.Garlands==1,"decor");Snap("jade");Visit(1);Snap("rose");Visit(1);Check(s.Garlands==0,"amber restored");Visit(4);Visit(4);Visit(4);Check(s.Secret==3&&s.Bag.Seeds[11]==2,"secret");
 int crop=(int)(s.Clock/24)%2==0?0:2;
 if(s.Bag.Fruit[crop]==0){Visit(0);for(int k=0;k<2;k++){SelectSlot(1+k*2);Visit(k);SelectSlot(0);Visit(k);}Garden.Rest(s);Visit(0);Visit(1);Portal(5);}
 Visit(2);Check(s.Festival==(int)(s.Clock/24),"festival");ttl=0;Snap("party");Postcard("Lanterns",19.8);
 var prior=Storage.Read();Check(prior.Keeper&&prior.Realm==5&&prior.Shards==5,"reload keeper");Visit(0);
 }
}
