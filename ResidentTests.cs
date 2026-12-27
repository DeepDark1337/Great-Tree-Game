using System;
using System.Drawing;
using System.Linq;
partial class Game {
 void CheckResidents(){
  for(int id=0;id<7;id++){
   var poses=Enumerable.Range(0,1200).Select(k=>ResidentPose(id,k*.01,0)).ToList();
   poses.Add(ResidentPose(id,2,.8));
   Check(poses.Distinct().Count()==4,"four poses "+id);
   foreach(int k in poses.Distinct()){
    var b=residentFrames[id,k];
    Check(b.GetPixel(0,0).A<8&&b.GetPixel(b.Width/2,125).A>128,"sprite alpha "+id+"/"+k);
   }
  }
  var original=s;
  try{
   for(int r=0;r<=5;r++){
    Island.World=s=new Save{Realm=r,Forest=r>0,Intro=false};
    int i=residentSpot[r];var p=Island.Spots[i];
    Check(PickWorld(p.X,p.Y-72)==i,"click portrait in world "+r);
    Check(!Island.Free(p.X,p.Y),"solid feet "+r);
    if(r<=1){
     s.X=p.X;s.Y=p.Y;Island.RestoreResidentSpace(s);
     Check(Island.Free(s.X,s.Y)&&Island.Nearest(s.X,s.Y)==i,"restore by resident "+r);
    }
    s.X=p.X-165;s.Y=p.Y;AdvanceResidents(.05);
    Check(nearby&&faceLeft&&greeting>1,"welcome from left "+r);
    s.X=p.X+78;AdvanceResidents(2);
    Check(!faceLeft&&greeting==0,"turn without repeating "+r);
   }
   Check(forest.Width>1440&&forest.Height>810,"native forest source");
  }finally{Island.World=s=original;nearby=false;lastRealm=-1;villageTime=greeting=0;}
 }
}
