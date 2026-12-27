using System;
using System.IO;
using System.Xml.Serialization;
using System.Linq;
public class Bed {
 public int Kind=-1; public bool Water; public double Age;
 public bool Ripe {get{return Kind>=0 && Age>=Book.Plants[Kind].Time;}}
}
public class Pet {
 public bool Home; public double Joy=50,Work,X,Y; public int Gifts;
}
public class Bag {
 public int[] Seeds={3,4,2,2,2},Fruit=new int[5]; public int Gold=25,Wool;
 public bool Trade(int i,bool sell){
 var p=Book.Plants[i];
 if(sell){if(Fruit[i]==0)return false;Fruit[i]--;Gold+=p.Price;}
 else {if(Gold<p.Buy)return false;Gold-=p.Buy;Seeds[i]++;}
 return true;
 }
}
public class Save {
 public int Version=1,Stage,Harvest,Slot=2,Size,Flowers;public bool Intro=true,Full,Fast;
 public int[] Bind={87,65,83,68,69};
 public double X=705,Y=420,Energy=100,Clock=17,LightShow;
 public Bag Bag=new Bag();
 public Pet[] Pets={new Pet(),new Pet()};
 public Bed[] Beds=Enumerable.Range(0,8).Select(i=>new Bed()).ToArray();
 public double[] Climate=new double[6],West=new double[6],East=new double[6];
 public bool[] Discovered=new bool[5];
 public double Hour{get{return Clock%24;}}
 public double Sun{get{return Math.Min(1,Math.Max(0,.5+Math.Sin((Hour-6)*Math.PI/12)*1.6));}}
}
static class Storage {
 public static string FileName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GreatTreeShards","island.xml");
 static XmlSerializer xml=new XmlSerializer(typeof(Save));
 public static Save Read(){
 foreach(string f in new[]{FileName,FileName+".bak"})if(File.Exists(f))try{
 using(var r=File.OpenRead(f)){var s=(Save)xml.Deserialize(r);if(s.Version>1)throw new NotSupportedException("Сохранение из более новой версии игры.");
 if(s.Version==1&&s.Beds.Length==8&&s.Stage>=0&&s.Stage<=6&&s.Beds.All(b=>b.Kind>=-1&&b.Kind<5))return s;}
 }catch(NotSupportedException){throw;}catch{}
 if(File.Exists(FileName)||File.Exists(FileName+".bak"))throw new IOException("Не удалось прочесть сохранение и резервную копию. Файлы сохранены.");
 return new Save();
 }
 public static void Write(Save s){
 var f=FileName;Directory.CreateDirectory(Path.GetDirectoryName(f));
 using(var w=File.Create(f+".tmp"))xml.Serialize(w,s);
 if(File.Exists(f))File.Replace(f+".tmp",f,f+".bak");else File.Move(f+".tmp",f);
 }
}
