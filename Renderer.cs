using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

partial class Game {
 // Keep alpha compositing in a premultiplied memory surface. Only the
 // finished opaque frame crosses the window/device boundary.
 WindowSurface surface;
 Bitmap frame,scenery;
 Graphics canvas;
 int backdropKey=-1;
 void DropCanvas(){
  DropTextures();DropHud();
  if(canvas!=null)canvas.Dispose();
  if(surface!=null){surface.Dispose();surface=null;}
  if(scenery!=null)scenery.Dispose();
  frame=scenery=null;canvas=null;backdropKey=-1;
 }
 void Configure(Graphics dc){
  dc.SmoothingMode=SmoothingMode.AntiAlias;
  dc.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
  float f=ScaleGame;
  dc.TranslateTransform(ClientSize.Width/2f-720*f,ClientSize.Height/2f-405*f);
  dc.ScaleTransform(f,f);
  dc.SetClip(new Rectangle(0,0,1440,810));
 }
 void PrepareCanvas(){
  if(frame!=null&&frame.Size==ClientSize)return;
  DropCanvas();
  zoom=ScaleGame;ox=ClientSize.Width/2f-720*zoom;oy=ClientSize.Height/2f-405*zoom;
  surface=new WindowSurface(ClientSize.Width,ClientSize.Height);frame=surface.Frame;
  canvas=Graphics.FromImage(frame);
  Configure(canvas);
  scenery=new Bitmap(frame.Width,frame.Height,PixelFormat.Format32bppPArgb);
 }
 void BackgroundLayer(){
  int key=s.Realm>0?1024+s.Realm*2+(s.Song?1:0):0;
  if(key!=backdropKey){
   using(var dc=Graphics.FromImage(scenery)){
    dc.Clear(Color.Black);Configure(dc);g=dc;
    try{
     if(s.Realm==0)PaintFarm();
     else if(s.Realm==1){
      dc.InterpolationMode=InterpolationMode.HighQualityBicubic;
      dc.PixelOffsetMode=PixelOffsetMode.HighQuality;
      using(var attr=new ImageAttributes()){
       attr.SetWrapMode(WrapMode.TileFlipXY);
       dc.DrawImage(forest,new Rectangle(0,0,1440,810),0,0,forest.Width,forest.Height,GraphicsUnit.Pixel,attr);
      }
      using(var shade=new SolidBrush(RGB(0x20273d,s.Song?12:37)))dc.FillRectangle(shade,0,0,1440,810);
     }else dc.DrawImage(worlds[s.Realm],0,0,1440,810);
    }finally{g=canvas;}
   }
   backdropKey=key;
  }
  var state=g.Save();
  g.ResetTransform();g.ResetClip();
  g.CompositingMode=CompositingMode.SourceCopy;
  g.DrawImageUnscaled(scenery,0,0);
  g.Restore(state);
 }
 readonly Bitmap[] hudTiles=new Bitmap[3];
 readonly Point[] hudOrigins=new Point[3];
 string hudState;
 System.Collections.Generic.KeyValuePair<Rectangle,Action>[] hudHits;
 void DropHud(){
  for(int i=0;i<3;i++)if(hudTiles[i]!=null){hudTiles[i].Dispose();hudTiles[i]=null;}
  hudState=null;
 }
 void HudTile(Bitmap layer,int i,int x,int y,int w,int h){
  int left=(int)(ox+x*zoom),top=(int)(oy+y*zoom);
  var bounds=Rectangle.FromLTRB(left,top,(int)Math.Ceiling(ox+(x+w)*zoom),(int)Math.Ceiling(oy+(y+h)*zoom));
  bounds.Intersect(ClientRectangle);
  hudOrigins[i]=bounds.Location;
  hudTiles[i]=layer.Clone(bounds,PixelFormat.Format32bppPArgb);
 }
 void DrawHudTiles(){
  // Dynamic time, energy and action hints stay outside the cached artwork.
  string key=Expansion.Title(s)+"|"+Expansion.Goal(s)+"|"+s.Forest+"|"+s.Stage+"|"+s.Shards+"|"+s.Token+
   "|"+s.Bag.Gold+"|"+s.Slot+"|"+s.Special+"|"+string.Join(",",s.Bag.Seeds);
  if(hudState!=key){
   DropHud();
   using(var layer=new Bitmap(frame.Width,frame.Height,PixelFormat.Format32bppPArgb)){
    using(var dc=Graphics.FromImage(layer)){
     Configure(dc);g=dc;
     try{DrawHudBase();}finally{g=canvas;}
    }
    HudTile(layer,0,20,18,450,162);
    HudTile(layer,1,1003,18,415,182);
    HudTile(layer,2,18,643,1402,164);
   }
   hudState=key;hudHits=buttons.ToArray();
  }else buttons.AddRange(hudHits);
  for(int i=0;i<3;i++)Blit(hudTiles[i],hudOrigins[i].X,hudOrigins[i].Y);
 }
 void PaintFarm(){
  g.DrawImage(land,0,0,1440,810);
  Grounded(0,550,350,315);
  Grounded(1,266,355,199);
  Grounded(2,1150,363,232);
  PathsAndPen();
 }
 bool resizing;
 protected override void OnResizeBegin(EventArgs e){
  resizing=true;base.OnResizeBegin(e);
 }
 protected override void OnResizeEnd(EventArgs e){
  resizing=false;base.OnResizeEnd(e);Invalidate();
 }
 protected override void OnPaint(PaintEventArgs e){
  if(ClientSize.Width<16||ClientSize.Height<16)return;
  if(resizing&&frame!=null){
   e.Graphics.DrawImage(frame,ClientRectangle);
   return;
  }
  PrepareCanvas();g=canvas;
  PaintScene();
  canvas.Flush(FlushIntention.Sync);
  surface.Present(e.Graphics);
 }
}
