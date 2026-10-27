using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
[assembly: System.Reflection.AssemblyTitle("MicLens-3000")]
[assembly: System.Reflection.AssemblyVersion("1.1.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.1.0.0")]
namespace KeepMic {
static class Program {
 [STAThread] static void Main(string[] args) {
  if(args.Length>0 && args[0]=="--list-devices") { foreach(Device d in Audio.Devices()) Console.WriteLine(d.Name); return; }
  Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Application.Run(new Panel());
 }
}
class Device { public string Id,Name; public override string ToString(){return Name;} }
static class LensArt {
 public static Bitmap Render(int size,bool on,float pulse=1f,float hue=0f){
  using(var large=new Bitmap(360,360,System.Drawing.Imaging.PixelFormat.Format32bppPArgb)){
   using(var g=Graphics.FromImage(large)){g.Clear(Color.Transparent);Draw(g,on,360,pulse,hue);}
   var result=new Bitmap(size,size,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
   using(var g=Graphics.FromImage(result)){g.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;g.DrawImage(large,new Rectangle(0,0,size,size),0,0,360,360,GraphicsUnit.Pixel);}return result;
  }
 }
 public static Color Tint(Color c,float hue){
  if(hue==0||c.R<=c.G*1.15||c.R<=c.B*1.15)return c;
  float h=((hue%360)+360)%360/60f;int sector=(int)h;float f=h-sector;float rr=0,gg=0,bb=0;
  switch(sector){case 0:rr=1;gg=f;break;case 1:rr=1-f;gg=1;break;case 2:gg=1;bb=f;break;case 3:gg=1-f;bb=1;break;case 4:rr=f;bb=1;break;default:rr=1;bb=1-f;break;}
  int floor=Math.Min(c.G,c.B),range=c.R-floor;
  return Color.FromArgb(c.A,floor+(int)(range*rr),floor+(int)(range*gg),floor+(int)(range*bb));
 }
 public static void Draw(Graphics g,bool on,int size,float pulse=1f,float hue=0f){
g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.ScaleTransform(size/180f,size/180f);int w=180;
  using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(1,1,w-2,w-2),Tint(Color.FromArgb(210,214,216),hue),Tint(Color.FromArgb(44,48,52),hue),45f))g.FillEllipse(b,1,1,w-2,w-2);
  using(var b=new SolidBrush(Tint(Color.FromArgb(12,13,16),hue)))g.FillEllipse(b,6,6,w-12,w-12);
  using(var p=new Pen(Tint(Color.FromArgb(106,110,115),hue),1))g.DrawEllipse(p,9,9,w-18,w-18);
  using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
   path.AddEllipse(14,14,w-28,w-28);using(var b=new System.Drawing.Drawing2D.PathGradientBrush(path)){b.CenterPoint=new PointF(w*.50f,w*.52f);b.CenterColor=on?Tint(Color.FromArgb(255,55,12),hue):Tint(Color.FromArgb(15,2,4),hue);b.SurroundColors=new[]{Tint(Color.FromArgb(4,4,7),hue)};if(on)b.InterpolationColors=new System.Drawing.Drawing2D.ColorBlend{Positions=new float[]{0f,.20f,.48f,.78f,1f},Colors=new[]{Tint(Color.FromArgb(5,2,5),hue),Tint(Color.FromArgb(96,3,4),hue),Tint(Color.FromArgb(155+(int)(50*pulse),8,4),hue),Tint(Color.FromArgb(215+(int)(40*pulse),25+(int)(10*pulse),6),hue),Tint(Color.FromArgb(235+(int)(20*pulse),48+(int)(24*pulse),16),hue)}};g.FillPath(b,path);}
  }
  int center=w/2;
  if(on){using(var glow=new System.Drawing.Drawing2D.GraphicsPath()){float radius=48+20*pulse;glow.AddEllipse(center-radius,center-radius,radius*2,radius*2);using(var b=new System.Drawing.Drawing2D.PathGradientBrush(glow)){b.InterpolationColors=new System.Drawing.Drawing2D.ColorBlend{Positions=new float[]{0f,.25f,.60f,1f},Colors=new[]{Tint(Color.FromArgb(0,255,0,0),hue),Tint(Color.FromArgb(40,255,8,2),hue),Tint(Color.FromArgb(110,255,45,8),hue),Tint(Color.FromArgb(100+(int)(100*pulse),255,104,24),hue)}};g.FillPath(b,glow);}}}
  using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
   int r=on?(16+(int)(10*pulse)):5;path.AddEllipse(center-r,center-r,2*r,2*r);using(var b=new System.Drawing.Drawing2D.PathGradientBrush(path)){b.CenterColor=on?Tint(Color.FromArgb(255,249,195),hue):Tint(Color.FromArgb(28,4,5),hue);b.SurroundColors=new[]{on?Tint(Color.FromArgb(236,17,0),hue):Tint(Color.FromArgb(8,1,3),hue)};g.FillPath(b,path);}
  }
  using(var p=new Pen(Tint(Color.FromArgb(35,255,255,255),hue),2))g.DrawArc(p,22,20,w-44,w-44,205,90);
  using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(40,29,w-80,26),Tint(Color.FromArgb(43,255,255,255),hue),Tint(Color.FromArgb(0,255,255,255),hue),90f))g.FillEllipse(b,40,29,w-80,26);

 }
}
static class SkinArt {
 struct Vertex {public float X,Y,Z;public Vertex(float x,float y,float z){X=x;Y=y;Z=z;}}
 class Facet {public int A,B,C;public float Depth;}
 static void Crystal(Graphics g,bool on,float pulse,float hue,double seconds){
  using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(6,6,78,78),Color.FromArgb(57,67,80),Color.FromArgb(19,25,34),90f))g.FillEllipse(b,6,6,78,78);
  using(var p=new Pen(Color.FromArgb(98,116,135),.7f))g.DrawEllipse(p,6.5f,6.5f,77,77);
  using(var b=new SolidBrush(Color.FromArgb(10,17,26)))g.FillEllipse(b,10,10,70,70);
  if(on)Radial(g,11,11,68,68,C(hue,(int)(80+65*pulse)),C(hue,0));
  Radial(g,24,62,42,10,Color.FromArgb(110,0,0,0),Color.Transparent);
  double angle=on?seconds*Math.PI*2/9.0+.38:.38;
  var vertices=new[]{new Vertex(0,-24,0),new Vertex(-18,10,-18),new Vertex(18,10,-18),new Vertex(18,10,18),new Vertex(-18,10,18)};
  var screen=new PointF[5];for(int i=0;i<5;i++){var v=vertices[i];float x=(float)(v.X*Math.Cos(angle)+v.Z*Math.Sin(angle)),z=(float)(-v.X*Math.Sin(angle)+v.Z*Math.Cos(angle));float y=v.Y*.53f+z*.848f;z=-v.Y*.848f+z*.53f;vertices[i]=new Vertex(x,y,z);float scale=180/(180-z);screen[i]=new PointF(45+x*scale,40+y*scale);}
  var faces=new List<Facet>();for(int i=0;i<4;i++){int a=i+1,b=(i+1)%4+1;faces.Add(new Facet{A=0,B=a,C=b,Depth=(vertices[0].Z+vertices[a].Z+vertices[b].Z)/3});}faces.Sort((a,b)=>a.Depth.CompareTo(b.Depth));
  Color accent=C(hue);foreach(var face in faces){var a=vertices[face.A];var b=vertices[face.B];var c=vertices[face.C];float ux=b.X-a.X,uy=b.Y-a.Y,uz=b.Z-a.Z,vx=c.X-a.X,vy=c.Y-a.Y,vz=c.Z-a.Z;float nx=uy*vz-uz*vy,ny=uz*vx-ux*vz,nz=ux*vy-uy*vx;float len=(float)Math.Sqrt(nx*nx+ny*ny+nz*nz);float shade=.22f+.78f*Math.Abs((-nx*.43f-ny*.56f+nz*.71f)/len);float bright=on?(0.82f+.23f*pulse)*shade:.25f*shade;
   Color fill=Color.FromArgb(255,(int)Math.Min(255,accent.R*bright+40*shade),(int)Math.Min(255,accent.G*bright+53*shade),(int)Math.Min(255,accent.B*bright+65*shade));var points=new[]{screen[face.A],screen[face.B],screen[face.C]};
   using(var path=new System.Drawing.Drawing2D.GraphicsPath()){path.AddPolygon(points);using(var brush=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(16,10,58,69),Color.FromArgb(Math.Min(255,fill.R+35),Math.Min(255,fill.G+43),Math.Min(255,fill.B+48)),fill,135f))g.FillPath(brush,path);using(var pen=new Pen(on?Color.FromArgb(180,220,242,255):Color.FromArgb(95,102,131,150),.55f))g.DrawPath(pen,path);}
   if(on&&shade>.76f){PointF mid=new PointF((points[1].X+points[2].X)*.5f,(points[1].Y+points[2].Y)*.5f);PointF inset=new PointF(points[0].X*.35f+mid.X*.65f,points[0].Y*.35f+mid.Y*.65f);using(var brush=new SolidBrush(Color.FromArgb((int)(68*shade),220,246,255)))g.FillPolygon(brush,new[]{points[0],points[1],inset});}
  }
 }

 public static string Theme="Beacon";
 public static readonly string[] Names={"Beacon","Halo","Signal","Prism","HAL"};
 static Color C(float hue,int alpha=255){var c=LensArt.Tint(Color.FromArgb(255,25,8),hue);return Color.FromArgb(alpha,c.R,c.G,c.B);}
 static System.Drawing.Drawing2D.GraphicsPath Round(float x,float y,float w,float h,float r){var p=new System.Drawing.Drawing2D.GraphicsPath();p.AddArc(x,y,r*2,r*2,180,90);p.AddArc(x+w-r*2,y,r*2,r*2,270,90);p.AddArc(x+w-r*2,y+h-r*2,r*2,r*2,0,90);p.AddArc(x,y+h-r*2,r*2,r*2,90,90);p.CloseFigure();return p;}
 static void Fill(Graphics g,System.Drawing.Drawing2D.GraphicsPath p,Color c){using(var b=new SolidBrush(c))g.FillPath(b,p);}
 static void Radial(Graphics g,float x,float y,float w,float h,Color center,Color edge){using(var p=new System.Drawing.Drawing2D.GraphicsPath()){p.AddEllipse(x,y,w,h);using(var b=new System.Drawing.Drawing2D.PathGradientBrush(p)){b.CenterColor=center;b.SurroundColors=new[]{edge};g.FillPath(b,p);}}}
 public static Bitmap Render(int size,bool on,float pulse,float hue,double seconds=0,bool opening=false){if(Theme=="HAL")return LensArt.Render(size,on,pulse,hue);using(var large=new Bitmap(360,360,System.Drawing.Imaging.PixelFormat.Format32bppPArgb)){
  using(var g=Graphics.FromImage(large)){g.Clear(Color.Transparent);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.ScaleTransform(4,4);var ink=Color.FromArgb(22,26,32);var edge=Color.FromArgb(70,78,88);var accent=C(hue);float strength=on?.62f+.38f*pulse:.10f;
   if(Theme=="Beacon"){
    Radial(g,3,5,84,84,Color.FromArgb(75,0,0,0),Color.Transparent);
    using(var b=new SolidBrush(Color.FromArgb(28,34,42)))g.FillEllipse(b,7,7,76,76);
    using(var p=new Pen(Color.FromArgb(66,80,94),.6f))g.DrawEllipse(p,8,8,74,74);
    using(var b=new SolidBrush(Color.FromArgb(12,17,23)))g.FillEllipse(b,11,11,68,68);
    if(on){Radial(g,12,12,66,66,C(hue,(int)(235*strength)),C(hue,0));Radial(g,23-3*pulse,23-3*pulse,44+6*pulse,44+6*pulse,C(hue,220),C(hue,0));}
    else Radial(g,21,21,48,48,C(hue,40),C(hue,0));

   }else if(Theme=="Halo"){
    using(var b=new SolidBrush(ink))g.FillEllipse(b,9,9,72,72);using(var p=new Pen(edge,.7f))g.DrawEllipse(p,9,9,72,72);
    if(on)for(int i=9;i>=1;i--)using(var p=new Pen(C(hue,(int)(8*strength)),i+5))g.DrawEllipse(p,17,17,56,56);
    using(var p=new Pen(on?C(hue,(int)(255*strength)):Color.FromArgb(61,70,80),on?3+2*pulse:2))g.DrawEllipse(p,17,17,56,56);
    using(var p=new Pen(on?Color.FromArgb(195,225,234,242):Color.FromArgb(95,110,125),1.5f)){p.StartCap=p.EndCap=System.Drawing.Drawing2D.LineCap.Round;g.DrawLine(p,45,34,45,43);g.DrawArc(p,37,37,16,16,-45,270);}
   }else if(Theme=="Signal"){
    using(var p=Round(3,22,84,46,23)){using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(3,22,84,46),Color.FromArgb(40,47,56),Color.FromArgb(18,23,30),90f))g.FillPath(b,p);using(var pen=new Pen(edge,.65f))g.DrawPath(pen,p);}
    if(on)Radial(g,10,27,36,36,C(hue,(int)(180*strength)),C(hue,0));
    using(var b=new SolidBrush(on?C(hue):Color.FromArgb(68,78,88)))g.FillEllipse(b,21,39,12,12);
    using(var f=new Font("Segoe UI",8,FontStyle.Bold,GraphicsUnit.Pixel))using(var b=new SolidBrush(on?Color.FromArgb(235,242,249):Color.FromArgb(137,152,167)))g.DrawString(opening?"...":on?"READY":"OFF",f,b,43,34);
    using(var p=new Pen(on?C(hue,(int)(220*strength)):Color.FromArgb(70,83,96),1.5f)){p.StartCap=p.EndCap=System.Drawing.Drawing2D.LineCap.Round;for(int i=0;i<4;i++){float h=on?3+(float)Math.Sin(i*1.4+pulse*2)*2:2;g.DrawLine(p,45+i*6,52-h,45+i*6,52+h);}}
   }else{
    Crystal(g,on,pulse,hue,seconds);
   }
  }
  var result=new Bitmap(size,size,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);using(var g=Graphics.FromImage(result)){g.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.DrawImage(large,new Rectangle(0,0,size,size),0,0,360,360,GraphicsUnit.Pixel);}return result;
 }}
}

class ConsoleMenuRenderer:ToolStripProfessionalRenderer {
 public ConsoleMenuRenderer(){RoundedEdges=false;}
 protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e){e.Graphics.Clear(Color.FromArgb(10,12,15));}
 protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e){using(var p=new Pen(Color.FromArgb(164,172,177)))e.Graphics.DrawRectangle(p,0,0,e.ToolStrip.Width-1,e.ToolStrip.Height-1);using(var p=new Pen(Color.FromArgb(51,58,63)))e.Graphics.DrawRectangle(p,2,2,e.ToolStrip.Width-5,e.ToolStrip.Height-5);}
 protected override void OnRenderImageMargin(ToolStripRenderEventArgs e){}
 protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){if(e.Item.Selected&&e.Item.Enabled){using(var b=new SolidBrush(Color.FromArgb(51,20,23)))e.Graphics.FillRectangle(b,5,0,e.Item.Width-10,e.Item.Height);using(var b=new SolidBrush(Color.FromArgb(235,42,27)))e.Graphics.FillRectangle(b,5,3,2,e.Item.Height-6);}}
 protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e){
  if((e.Item.Tag as string)=="grille"){var g=e.Graphics;var area=new Rectangle(12,6,e.Item.Width-24,24);using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(area,Color.FromArgb(186,193,196),Color.FromArgb(105,117,123),90f))g.FillRectangle(b,area);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var b=new SolidBrush(Color.FromArgb(18,23,27)))for(int row=0;row<4;row++)for(int x=area.Left+5+(row%2)*3;x<area.Right-3;x+=7)g.FillEllipse(b,x,area.Top+3+row*5,3,3);return;}
  if((e.Item.Tag as string)=="brand"){
   var g=e.Graphics;if(SkinArt.Theme!="HAL"){using(var f=new Font("Segoe UI",14,FontStyle.Bold))TextRenderer.DrawText(g,SkinArt.Theme,f,new Point(14,7),Color.FromArgb(233,239,245));using(var f=new Font("Segoe UI",8))TextRenderer.DrawText(g,"MICLENS–3000   /   v1.1.0",f,new Point(15,35),Color.FromArgb(130,150,169));return;}int x=12,y=9,w=e.Item.Width-24,h=37;
   using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(x,y,137,h),Color.FromArgb(8,139,205),Color.FromArgb(0,80,135),90f))g.FillRectangle(b,x,y,137,h);
   using(var b=new SolidBrush(Color.FromArgb(26,33,39)))g.FillRectangle(b,x+137,y,w-137,h);
   using(var p=new Pen(Color.FromArgb(173,183,190),2))g.DrawRectangle(p,x,y,w,h);
   using(var f=new Font("Segoe UI",16,FontStyle.Bold)){TextRenderer.DrawText(g,"MicLens",f,new Rectangle(x+5,y+1,127,h),Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);TextRenderer.DrawText(g,"3000",f,new Rectangle(x+142,y+1,w-147,h),Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);}return;
  }
  string tag=e.Item.Tag as string;
  if(tag!=null&&tag.StartsWith("status:")){
   bool on=tag=="status:ON";var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   using(var b=new SolidBrush(on?Color.FromArgb(255,48,20):Color.FromArgb(85,31,34)))g.FillEllipse(b,16,10,7,7);
   using(var f=new Font("Segoe UI",8,FontStyle.Bold))TextRenderer.DrawText(g,tag.Substring(7)=="ON"?"MICROPHONE LINK ACTIVE":tag.Substring(7)=="OFF"?"MICROPHONE LINK OFFLINE":"CONNECTING / RELEASING",f,new Point(31,6),Color.FromArgb(207,214,219));
   using(var f=new Font("Segoe UI",8))TextRenderer.DrawText(g,e.Text,f,new Rectangle(31,23,e.Item.Width-43,22),Color.FromArgb(133,146,155),TextFormatFlags.EndEllipsis);return;
  }
  e.TextColor=e.Item.Enabled?Color.FromArgb(225,230,234):Color.FromArgb(99,110,119);base.OnRenderItemText(e);
 }
 protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e){using(var p=new Pen(Color.FromArgb(48,58,66)))e.Graphics.DrawLine(p,15,e.Item.Height/2,e.Item.Width-15,e.Item.Height/2);}
 protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e){e.ArrowColor=Color.FromArgb(157,175,188);base.OnRenderArrow(e);}
 protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e){using(var p=new Pen(Color.FromArgb(255,75,46),2)){var r=e.ImageRectangle;e.Graphics.DrawLines(p,new[]{new Point(r.X+2,r.Y+7),new Point(r.X+6,r.Y+11),new Point(r.X+13,r.Y+3)});}}
}

class Panel:Form {
 static string StartupCommand(){return "\""+Application.ExecutablePath+"\"";}
 static bool StartupEnabled(){using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run")){return key!=null&&String.Equals(key.GetValue("MicLens") as string,StartupCommand(),StringComparison.OrdinalIgnoreCase);}}

 string lightColour=LoadColour();
 static readonly string[] ColourNames={"Red","Blue","Green","Amber","Cycle colours"};
 static string LoadColour(){try{using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\MicLens-3000")){string value=key==null?null:key.GetValue("LightColour") as string;return Array.IndexOf(new[]{"Red","Blue","Green","Amber","Cycle colours"},value)>=0?value:"Blue";}}catch{return "Blue";}}
 float LightHue(){if(lightColour=="Cycle colours"){
  double position=(pulseClock.Elapsed.TotalSeconds/3.0)%4;int index=(int)position;float fraction=(float)(position-index);fraction=fraction*fraction*(3-2*fraction);float[] hues={0,210,120,38,0};return hues[index]+(hues[index+1]-hues[index])*fraction;
 }return lightColour=="Blue"?210:lightColour=="Green"?120:lightColour=="Amber"?38:0;}
 readonly System.Windows.Forms.Timer pulseTimer=new System.Windows.Forms.Timer(); readonly System.Diagnostics.Stopwatch pulseClock=System.Diagnostics.Stopwatch.StartNew(); float pulseLevel=1f;
 protected override CreateParams CreateParams {get{var cp=base.CreateParams;cp.ExStyle|=0x80000;return cp;}}
 protected override void OnShown(EventArgs e){var area=Screen.PrimaryScreen.WorkingArea;Location=new Point(area.Right-Width-24,area.Bottom-Height-24);base.OnShown(e);RenderLens();}
 protected override void OnLocationChanged(EventArgs e){base.OnLocationChanged(e);if(IsHandleCreated&&toggle!=null)RenderLens();}
 void RenderLens(){if(!IsHandleCreated||IsDisposed)return;using(var image=SkinArt.Render(90,toggle.Text=="ON"||toggle.Text=="OPENING",toggle.Text=="OPENING"?.25f+.25f*pulseLevel:pulseLevel,LightHue(),pulseClock.Elapsed.TotalSeconds,toggle.Text=="OPENING")){
  if(toggle.Text=="OPENING")using(var g=Graphics.FromImage(image)){g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;int active=(int)(pulseClock.Elapsed.TotalSeconds*4)%3;for(int i=0;i<3;i++)using(var b=new SolidBrush(i==active?Color.FromArgb(245,233,239,246):Color.FromArgb(95,160,176,192)))g.FillEllipse(b,37+i*6,85,3,3);}
  IntPtr screen=GetDC(IntPtr.Zero),dc=CreateCompatibleDC(screen),bitmap=IntPtr.Zero,old=IntPtr.Zero;
  try{bitmap=image.GetHbitmap(Color.FromArgb(0));old=SelectObject(dc,bitmap);var position=new NativePoint(Left,Top);var source=new NativePoint(0,0);var size=new NativeSize(90,90);var blend=new Blend{Op=0,Flags=0,Alpha=255,Format=1};if(!UpdateLayeredWindow(Handle,screen,ref position,ref size,dc,ref source,0,ref blend,2))throw new System.ComponentModel.Win32Exception();}
  finally{if(old!=IntPtr.Zero)SelectObject(dc,old);if(bitmap!=IntPtr.Zero)DeleteObject(bitmap);DeleteDC(dc);ReleaseDC(IntPtr.Zero,screen);}
 }}
 [StructLayout(LayoutKind.Sequential)]struct NativePoint{public int X,Y;public NativePoint(int x,int y){X=x;Y=y;}}
 [StructLayout(LayoutKind.Sequential)]struct NativeSize{public int W,H;public NativeSize(int w,int h){W=w;H=h;}}
 [StructLayout(LayoutKind.Sequential,Pack=1)]struct Blend{public byte Op,Flags,Alpha,Format;}
 [DllImport("user32.dll",SetLastError=true)]static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr dest,ref NativePoint position,ref NativeSize size,IntPtr source,ref NativePoint origin,uint key,ref Blend blend,uint flags);
 [DllImport("user32.dll")]static extern IntPtr GetDC(IntPtr hwnd);
 [DllImport("user32.dll")]static extern int ReleaseDC(IntPtr hwnd,IntPtr dc);
 [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
 [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);


 readonly ComboBox devices=new ComboBox(); readonly Button toggle=new Button(),refresh=new Button(),exit=new Button(); readonly Label status=new Label(); readonly ToolTip tips=new ToolTip();
 string hoverText=""; bool hoverVisible;
 Size HoverSize(){var size=TextRenderer.MeasureText(hoverText,SystemFonts.MessageBoxFont);return new Size(size.Width+18,size.Height+12);}
 void ShowHover(){if(dragging||String.IsNullOrEmpty(hoverText))return;var size=HoverSize();var area=Screen.FromControl(this).WorkingArea;int x=Math.Max(area.Left,Math.Min(Left+(Width-size.Width)/2,area.Right-size.Width));int y=Top-size.Height-12;if(y<area.Top)y=Bottom+12;tips.Show(hoverText,this,new Point(x-Left,y-Top),6000);hoverVisible=true;}
 void HideHover(){tips.Hide(this);hoverVisible=false;}
 Thread worker; ManualResetEvent stop; bool closing; bool dragging;
 public Panel(){
  pulseTimer.Interval=40;pulseTimer.Tick+=(s,e)=>{pulseLevel=(float)(.5+.5*Math.Cos(pulseClock.Elapsed.TotalSeconds*2*Math.PI/1.6));RenderLens();};
  try{using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\MicLens-3000")){string saved=key==null?null:key.GetValue("Theme") as string;if(saved==null){using(var preview=Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software\\MicLens-3000-Preview"))saved=preview==null?null:preview.GetValue("Theme") as string;}if(Array.IndexOf(SkinArt.Names,saved)>=0)SkinArt.Theme=saved;}}catch{}
  Text="MicLens-3000";ClientSize=new Size(90,90);FormBorderStyle=FormBorderStyle.None;TopMost=true;StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;
  Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);Cursor=Cursors.Hand;tips.Popup+=(s,e)=>e.ToolTipSize=HoverSize();MouseHover+=(s,e)=>ShowHover();MouseLeave+=(s,e)=>HideHover();
  bool moved=false;Point origin=Point.Empty,windowOrigin=Point.Empty;
  MouseDown+=(s,e)=>{HideHover();if(e.Button==MouseButtons.Left){dragging=true;moved=false;origin=Cursor.Position;windowOrigin=Location;}};
  MouseMove+=(s,e)=>{if(dragging){Point now=Cursor.Position;if(Math.Abs(now.X-origin.X)>4||Math.Abs(now.Y-origin.Y)>4)moved=true;if(moved)Location=new Point(windowOrigin.X+now.X-origin.X,windowOrigin.Y+now.Y-origin.Y);}};
  MouseUp+=(s,e)=>{dragging=false;};MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Middle)NextSkin();else if(e.Button==MouseButtons.Left&&!moved&&toggle.Enabled)Switch();};
  var menu=new ContextMenuStrip();menu.Font=new Font("Segoe UI",10);menu.BackColor=Color.FromArgb(28,29,33);menu.ForeColor=Color.WhiteSmoke;menu.ShowImageMargin=true;menu.Renderer=new ConsoleMenuRenderer();menu.Padding=new Padding(5,5,5,9);menu.MinimumSize=new Size(294,0);menu.ShowCheckMargin=false;
  menu.Opening+=(s,e)=>{HideHover();
   menu.Items.Clear();var brand=new ToolStripMenuItem("MicLens-3000 v1.1.0");brand.Tag="brand";brand.Enabled=false;brand.AutoSize=false;brand.Size=new Size(284,57);menu.Items.Add(brand);var heading=new ToolStripMenuItem(status.Text);heading.Tag="status:"+toggle.Text;heading.Enabled=false;heading.AutoSize=false;heading.Size=new Size(284,49);menu.Items.Add(heading);
   menu.Items.Add(new ToolStripSeparator());var select=new ToolStripMenuItem("Microphone");select.Enabled=worker==null;select.DropDown.Renderer=menu.Renderer;select.DropDown.Padding=new Padding(5);
   foreach(Device d in devices.Items){Device chosen=d;var item=new ToolStripMenuItem(d.Name);item.Checked=devices.SelectedItem==d;item.Click+=(a,b)=>{devices.SelectedItem=chosen;State("OFF","Microphone released",false);};select.DropDownItems.Add(item);}menu.Items.Add(select);
   var next=new ToolStripMenuItem("Next appearance   ·   middle-click");next.Click+=(a,b)=>NextSkin();menu.Items.Add(next);
   var skins=new ToolStripMenuItem("Appearance · "+SkinArt.Theme);skins.DropDown.Renderer=menu.Renderer;foreach(string name in SkinArt.Names){string chosen=name;var option=new ToolStripMenuItem(name);option.Checked=SkinArt.Theme==name;option.Click+=(a,b)=>SetSkin(chosen);skins.DropDownItems.Add(option);}menu.Items.Add(skins);
   var colours=new ToolStripMenuItem("Light colour");colours.DropDown.Renderer=menu.Renderer;colours.DropDown.Padding=new Padding(5);foreach(string name in ColourNames){string chosen=name;var option=new ToolStripMenuItem(name);option.Checked=lightColour==name;option.Click+=(a,b)=>{try{using(var key=Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\MicLens-3000"))key.SetValue("LightColour",chosen);lightColour=chosen;RenderLens();}catch(Exception ex){MessageBox.Show(this,"Could not save colour: "+ex.Message,"MicLens-3000");}};colours.DropDownItems.Add(option);}menu.Items.Add(colours);
   var reload=new ToolStripMenuItem("Refresh microphones");reload.Enabled=worker==null;reload.Click+=(a,b)=>Reload();menu.Items.Add(reload);

   var startup=new ToolStripMenuItem("Open with Windows");startup.Checked=StartupEnabled();startup.Click+=(a,b)=>{try{using(var key=Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run")){if(StartupEnabled())key.DeleteValue("MicLens",false);else key.SetValue("MicLens",StartupCommand());}}catch(Exception ex){MessageBox.Show(this,"Could not change startup: "+ex.Message,"MicLens-3000");}};menu.Items.Add(startup);
   menu.Items.Add(new ToolStripSeparator());var quit=new ToolStripMenuItem("Exit");quit.Click+=(a,b)=>Close();menu.Items.Add(quit);var grille=new ToolStripMenuItem("Speaker grille decoration");grille.Tag="grille";grille.Enabled=false;grille.AutoSize=false;grille.Size=new Size(284,37);if(SkinArt.Theme=="HAL")menu.Items.Add(grille);foreach(ToolStripItem item in menu.Items){if(item.Tag==null&&!(item is ToolStripSeparator)){item.AutoSize=false;item.Size=new Size(284,32);}}
  };toggle.ContextMenuStrip=menu;ContextMenuStrip=menu;
  State("OFF","Microphone released",false);Reload();
 }
 void SetSkin(string name){SkinArt.Theme=name;try{using(var key=Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software\\MicLens-3000"))key.SetValue("Theme",name);}catch{}RenderLens();}
 void NextSkin(){SetSkin(SkinArt.Names[(Array.IndexOf(SkinArt.Names,SkinArt.Theme)+1)%SkinArt.Names.Length]);}
 void Reload(){try{devices.Items.Clear();foreach(Device d in Audio.Devices())devices.Items.Add(d);int match=-1,count=0;for(int i=0;i<devices.Items.Count;i++)if(((Device)devices.Items[i]).Name.IndexOf("Zone 300",StringComparison.OrdinalIgnoreCase)>=0){match=i;count++;}devices.SelectedIndex=count==1?match:-1; status.Text=count==1?"Microphone released":"Choose your headset microphone";}catch(Exception e){status.Text="Device list failed: "+e.Message;}}
 void State(string label,string message,bool glow){toggle.Text=label;if(label=="ON"||label=="OPENING"){if(toggle.Text!="ON")pulseClock.Restart();pulseLevel=1f;pulseTimer.Start();}else pulseTimer.Stop();toggle.AccessibleName="Microphone "+label;RenderLens();status.Text=message;hoverText=label+" · "+message+"\nClick to toggle · Drag to move\nMiddle-click to change appearance\nRight-click for appearance, colours and microphone";if(hoverVisible)ShowHover();Invalidate();}
 void Post(Action action){if(!closing&&!IsDisposed&&IsHandleCreated)try{BeginInvoke(action);}catch(InvalidOperationException){}}
 void Switch(){
  if(worker!=null){Stop();return;} Device d=devices.SelectedItem as Device;if(d==null){status.Text="Select the Zone 300 microphone first";toggle.ContextMenuStrip.Show(this,new Point(Width/2,Height/2));return;}
  devices.Enabled=refresh.Enabled=false;State("OPENING","Opening microphone...",false);stop=new ManualResetEvent(false);var signal=stop;
  worker=new Thread(()=>{string error=null;try{Audio.Run(d.Id,signal,()=>Post(()=>{if(!signal.WaitOne(0))State("ON","Microphone held open - click to stop",true);}));}catch(Exception e){error=e.Message;}finally{Post(()=>{worker=null;signal.Dispose();stop=null;devices.Enabled=refresh.Enabled=true;State("OFF",error==null?"Microphone released":"Stopped: "+error,false);});}});worker.IsBackground=true;worker.SetApartmentState(ApartmentState.MTA);worker.Start();
 }
 void Stop(){if(stop!=null){State("...","Releasing microphone...",false);stop.Set();toggle.Enabled=false;var t=new System.Windows.Forms.Timer();t.Interval=30;t.Tick+=(s,e)=>{if(worker==null){toggle.Enabled=true;t.Stop();t.Dispose();}};t.Start();}}
 protected override void OnFormClosing(FormClosingEventArgs e){closing=true;HideHover();tips.Dispose();pulseTimer.Stop();pulseTimer.Dispose();if(stop!=null)stop.Set();if(worker!=null)worker.Join();base.OnFormClosing(e);}
}
static class Audio {
 static void Check(int hr){if(hr<0)Marshal.ThrowExceptionForHR(hr);}
 static void Free(object o){if(o!=null&&Marshal.IsComObject(o))Marshal.ReleaseComObject(o);}
 public static List<Device> Devices(){var result=new List<Device>();IMMDeviceEnumerator en=null;IMMDeviceCollection col=null;try{en=(IMMDeviceEnumerator)new Enumerator();Check(en.EnumAudioEndpoints(1,1,out col));uint n;Check(col.GetCount(out n));for(uint i=0;i<n;i++){IMMDevice dev=null;IPropertyStore props=null;IntPtr v=Marshal.AllocCoTaskMem(24);for(int k=0;k<24;k++)Marshal.WriteByte(v,k,0);try{Check(col.Item(i,out dev));string id;Check(dev.GetId(out id));Check(dev.OpenPropertyStore(0,out props));var key=new PropertyKey{fmtid=new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"),pid=14};Check(props.GetValue(ref key,v));string name=Marshal.PtrToStringUni(Marshal.ReadIntPtr(v,8));result.Add(new Device{Id=id,Name=name??"Unnamed microphone"});}finally{PropVariantClear(v);Marshal.FreeCoTaskMem(v);Free(props);Free(dev);}}}finally{Free(col);Free(en);}return result;}
 public static void Run(string id,ManualResetEvent stop,Action opened){IMMDeviceEnumerator en=null;IMMDevice dev=null;IAudioClient client=null;IAudioCaptureClient capture=null;IntPtr format=IntPtr.Zero;bool started=false;try{en=(IMMDeviceEnumerator)new Enumerator();Check(en.GetDevice(id,out dev));object obj;Guid iid=typeof(IAudioClient).GUID;Check(dev.Activate(ref iid,23,IntPtr.Zero,out obj));client=(IAudioClient)obj;Check(client.GetMixFormat(out format));Check(client.Initialize(0,0,1000000,0,format,IntPtr.Zero));iid=typeof(IAudioCaptureClient).GUID;Check(client.GetService(ref iid,out obj));capture=(IAudioCaptureClient)obj;Check(client.Start());started=true;bool announced=false;var clock=System.Diagnostics.Stopwatch.StartNew();long lastPacket=0;while(!stop.WaitOne(10)){if(clock.ElapsedMilliseconds-lastPacket>10000)throw new Exception("No microphone data. Reconnect headset.");uint state;Check(dev.GetState(out state));if(state!=1)throw new Exception("Headset disconnected");uint frames;Check(capture.GetNextPacketSize(out frames));while(frames>0 && !stop.WaitOne(0)){IntPtr data;uint count,flags;ulong position,time;Check(capture.GetBuffer(out data,out count,out flags,out position,out time));Check(capture.ReleaseBuffer(count));lastPacket=clock.ElapsedMilliseconds;if(!announced){announced=true;opened();}Check(capture.GetNextPacketSize(out frames));}}}finally{if(started)client.Stop();if(format!=IntPtr.Zero)Marshal.FreeCoTaskMem(format);Free(capture);Free(client);Free(dev);Free(en);}}
 [DllImport("ole32.dll")]static extern int PropVariantClear(IntPtr p);
}
[StructLayout(LayoutKind.Sequential)]struct PropertyKey{public Guid fmtid;public uint pid;}
[ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]class Enumerator{}
[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IMMDeviceEnumerator{
 [PreserveSig]int EnumAudioEndpoints(int flow,uint mask,out IMMDeviceCollection devices);[PreserveSig]int GetDefaultAudioEndpoint(int flow,int role,out IMMDevice device);[PreserveSig]int GetDevice([MarshalAs(UnmanagedType.LPWStr)]string id,out IMMDevice device);}
[ComImport,Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IMMDeviceCollection{[PreserveSig]int GetCount(out uint count);[PreserveSig]int Item(uint index,out IMMDevice device);}
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IMMDevice{[PreserveSig]int Activate(ref Guid iid,uint context,IntPtr parameters,[MarshalAs(UnmanagedType.IUnknown)]out object instance);[PreserveSig]int OpenPropertyStore(uint access,out IPropertyStore store);[PreserveSig]int GetId([MarshalAs(UnmanagedType.LPWStr)]out string id);[PreserveSig]int GetState(out uint state);}
[ComImport,Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IPropertyStore{[PreserveSig]int GetCount(out uint n);[PreserveSig]int GetAt(uint i,out PropertyKey key);[PreserveSig]int GetValue(ref PropertyKey key,IntPtr value);}
[ComImport,Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IAudioClient{
 [PreserveSig]int Initialize(int share,uint flags,long duration,long periodicity,IntPtr format,IntPtr session);[PreserveSig]int GetBufferSize(out uint frames);[PreserveSig]int GetStreamLatency(out long latency);[PreserveSig]int GetCurrentPadding(out uint frames);[PreserveSig]int IsFormatSupported(int share,IntPtr format,out IntPtr closest);[PreserveSig]int GetMixFormat(out IntPtr format);[PreserveSig]int GetDevicePeriod(out long normal,out long min);[PreserveSig]int Start();[PreserveSig]int Stop();[PreserveSig]int Reset();[PreserveSig]int SetEventHandle(IntPtr handle);[PreserveSig]int GetService(ref Guid iid,[MarshalAs(UnmanagedType.IUnknown)]out object service);}
[ComImport,Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]interface IAudioCaptureClient{[PreserveSig]int GetBuffer(out IntPtr data,out uint frames,out uint flags,out ulong position,out ulong time);[PreserveSig]int ReleaseBuffer(uint frames);[PreserveSig]int GetNextPacketSize(out uint frames);}
}

























