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
 public int[] Seeds={3,4,2,2,2,0,0,0,0,0,0,0},Fruit=new int[12]; public int Gold=25,Wool;
 public bool Trade(int i,bool sell){
 var p=Book.Plants[i];
 if(sell){if(Fruit[i]==0)return false;Fruit[i]--;Gold+=p.Price;}
 else {if(p.Buy==0||Gold<p.Buy)return false;Gold-=p.Buy;Seeds[i]++;}
 return true;
 }
}
public class Save {
 public int SpringDay=-1,PostDay=-1,Realm,Wind,Mail,Lights=2,Festival=-1,Garlands,Token,Secret;
 public bool Root,Thaw,Air,Glow,Keeper,Bottle;
 public int[] Fires={0,0,0};public double NextBloom;
 public int Shards{get{return (Stage==6?1:0)+(Root?1:0)+(Thaw?1:0)+(Air?1:0)+(Glow?1:0);}}
 public bool Forest,Met,Song,Reward,Can,MirGift; public int Mira,Fern,Sequence,Spore,Special=5; public int[] Sites={-1,-1,-1,-1}; public double NextSpores; public int Version=3,Stage,Harvest,Slot=2,Size,Flowers;public bool Intro=true,Full,Fast;
 public int[] Bind={87,65,83,68,69};
 public double X=705,Y=420,Energy=100,Clock=17,LightShow;
 public Bag Bag=new Bag();
 public Pet[] Pets={new Pet(),new Pet(),new Pet(),new Pet()};
 public Bed[] Beds=Enumerable.Range(0,8).Select(i=>new Bed()).ToArray();
 public double[] Climate=new double[6],West=new double[6],East=new double[6];
 public bool[] Discovered=new bool[12];
 public double Hour{get{return Clock%24;}}
 public double Sun{get{return Math.Min(1,Math.Max(0,.5+Math.Sin((Hour-6)*Math.PI/12)*1.6));}}
}
static class Storage {
 public static string FileName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"GreatTreeShards","island-v3.xml");
 public static string Original=Path.Combine(Path.GetDirectoryName(FileName),"island.xml");
 static XmlSerializer xml=new XmlSerializer(typeof(Save));
 public static Save Read(){
 var src=File.Exists(FileName)||File.Exists(FileName+".bak")?FileName:Original;
 var prev=Path.Combine(Path.GetDirectoryName(FileName),"island-v2.xml");
 if(src==Original&&(File.Exists(prev)||File.Exists(prev+".bak")))src=prev;
 foreach(string f in new[]{src,src+".bak"})if(File.Exists(f))try{
 using(var r=File.OpenRead(f)){var s=(Save)xml.Deserialize(r);if(s.Version>3)throw new NotSupportedException("Сохранение из более новой версии игры.");
 if(s.Version==1){ Array.Resize(ref s.Bag.Seeds,8);Array.Resize(ref s.Bag.Fruit,8);Array.Resize(ref s.Discovered,8);Array.Resize(ref s.Pets,4);s.Pets[2]=new Pet();s.Pets[3]=new Pet();s.Version=2;}
 if(s.Version==2){Array.Resize(ref s.Bag.Seeds,12);Array.Resize(ref s.Bag.Fruit,12);Array.Resize(ref s.Discovered,12);s.Version=3;if(s.Forest){s.Realm=1;s.X=391;s.Y=371;}}
 if(s.Version==3&&s.Realm>=0&&s.Realm<=5&&s.Bag.Seeds.Length==12&&s.Bag.Fruit.Length==12&&s.Beds.Length==8&&s.Stage>=0&&s.Stage<=6&&s.Beds.All(b=>b.Kind>=-1&&b.Kind<12))return s;}
 }catch(NotSupportedException){throw;}catch{}
 if(File.Exists(src)||File.Exists(src+".bak"))throw new IOException("Не удалось прочесть сохранение и резервную копию. Файлы сохранены.");
 return new Save();
 }
 public static void Write(Save s){
 var f=FileName;Directory.CreateDirectory(Path.GetDirectoryName(f));
 using(var w=File.Create(f+".tmp"))xml.Serialize(w,s);
 if(File.Exists(f))File.Replace(f+".tmp",f,f+".bak");else File.Move(f+".tmp",f);
 }
}
