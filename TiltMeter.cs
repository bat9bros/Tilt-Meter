using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections.Generic;
class Desk:Form {
 static Color C(string s){return ColorTranslator.FromHtml("#"+s);}
 Color mint=C("62E7C3");
 Timer timer=new Timer();
 Label L(string s,int y,int size,int x=24){
 var l=new Label{Text=s,AutoSize=true,Location=new Point(x,y),Font=new Font("Segoe UI",size,FontStyle.Bold)};
 Controls.Add(l);return l;}
 Button B(string s,int x,int y,int w,Action a){
 var b=new Button{Text=s,Bounds=new Rectangle(x,y,w,40),FlatStyle=FlatStyle.Flat,BackColor=C("293247"),Cursor=Cursors.Hand};
 b.FlatAppearance.BorderSize=0;b.Click+=delegate{a();};Controls.Add(b);return b;}
 public Desk(){
 ForeColor=Color.White;BackColor=C("111724");Font=new Font("Segoe UI",10);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;DoubleBuffered=true;
 Init();}
 [STAThread]static void Main(string[] args){
 Application.EnableVisualStyles();
 using(var m=new System.Threading.Mutex(false,"LocalModal"+Application.ExecutablePath.GetHashCode())){
 using(var f=new Desk()){
 if(args.Length>0 && args[0]=="--test"){f.Test();return;}
 if(!m.WaitOne(0)){MessageBox.Show("Уже запущено");return;}
 Application.Run(f);}}}
#if TILT
 [StructLayout(LayoutKind.Sequential)]struct Device{public ushort page,usage;public uint flags;public IntPtr target;}
 [DllImport("user32.dll")]static extern bool RegisterRawInputDevices(Device[] d,uint n,uint size);
 [DllImport("user32.dll")]static extern uint GetRawInputData(IntPtr h,uint command,IntPtr data,ref uint size,uint header);
 IntPtr buf=Marshal.AllocHGlobal(128);
 bool pause;int hits,peak,clicks;
 int[] mouse=new int[10];
 int[] bins=new int[10];int pos;
 Label value,status,rate;Button toggle;
 HashSet<int> held=new HashSet<int>();
 protected override void WndProc(ref Message m){
 if(m.Msg==255 && !pause){
 uint n=128;int off=8+2*IntPtr.Size;
 uint r=GetRawInputData(m.LParam,0x10000003,buf,ref n,(uint)off);
 if(r>=off+16 && r<=128 && Marshal.ReadInt32(buf)==1){
 int flags=Marshal.ReadInt16(buf,off+2);
 int id=Marshal.ReadInt16(buf,off)+(flags&6)*65536;
 if((flags&1)!=0)held.Remove(id);else if(held.Add(id))hits++;
 }
 else if(r>=off+6 && r<=128 && Marshal.ReadInt32(buf)==0){
 int bits=Marshal.ReadInt16(buf,off+4)&0x155;
 while(bits!=0){clicks++;bits&=bits-1;}
 }
 }
 base.WndProc(ref m);}
 void Tick(){
 mouse[pos%10]=clicks;clicks=0;bins[pos++%10]=hits;hits=0;int sum=0;foreach(int i in bins)sum+=i;
 int mc=0;foreach(int i in mouse)mc+=i;sum+=mc;int score=Math.Min(100,sum*2);peak=Math.Max(peak,score);
 value.Text=score+"%";value.ForeColor=score<45?mint:score<75?Color.Gold:Color.Salmon;
 status.Text=score<20?"Спокойно":score<45?"В игре":score<75?"Закипаешь":"Побереги клаву";
 rate.Text="Мышь "+mc+"    Клавиши "+(sum-mc)+"    Пик "+peak+"%";
 Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 base.OnPaint(e);if(value==null)return;
 using(var br=new SolidBrush(value.ForeColor)){
 int sum=0;foreach(int i in bins)sum+=i;foreach(int i in mouse)sum+=i;
 for(int i=0;i<30;i++)e.Graphics.FillRectangle(i*50<sum*30?br:Brushes.DarkSlateGray,25+i*10,111,7,17);}}
 
 [StructLayout(LayoutKind.Sequential)]struct Accent{public int state,flags,color,anim;}
 [StructLayout(LayoutKind.Sequential)]struct Data{public int attr;public IntPtr ptr;public int size;}
 [DllImport("user32.dll")]static extern int SetWindowCompositionAttribute(IntPtr h,ref Data d);
 [DllImport("user32.dll")]static extern bool ReleaseCapture();
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr h,int m,int w,int l);
 void Drag(object o,MouseEventArgs e){if(e.Button==MouseButtons.Left){ReleaseCapture();SendMessage(Handle,161,2,0);}}
 protected override void OnPaintBackground(PaintEventArgs e){
 using(var grad=new LinearGradientBrush(ClientRectangle,C("485B77"),C("15192E"),60f))e.Graphics.FillRectangle(grad,ClientRectangle);
 using(var pen=new Pen(Color.FromArgb(140,224,250,255),2))using(var path=Round())e.Graphics.DrawPath(pen,path);}
 GraphicsPath Round(){var p=new GraphicsPath();p.AddArc(1,1,44,44,180,90);p.AddArc(Width-46,1,44,44,270,90);p.AddArc(Width-46,Height-46,44,44,0,90);p.AddArc(1,Height-46,44,44,90,90);p.CloseFigure();return p;}
 void Init(){
 FormBorderStyle=FormBorderStyle.None;Opacity=.83;Text="Tilt Meter";ClientSize=new Size(350,240);
 L("TILT   /   5 СЕК",15,10).ForeColor=mint;value=L("",38,31);status=L("",62,12,158);rate=L("",143,11);
 toggle=B("Пауза",24,182,105,delegate{pause=!pause;timer.Enabled=!pause;toggle.Text=pause?"Старт":"Пауза";Reset();if(pause)status.Text="На паузе";});
 B("Сброс",136,182,84,Reset);
 Button pin=null;pin=B("Поверх",227,182,99,delegate{TopMost=!TopMost;pin.ForeColor=TopMost?mint:Color.White;});
 B("×",296,8,36,Close);B("−",254,8,36,delegate{WindowState=FormWindowState.Minimized;});
 Button glass=null;glass=B("83%",183,8,65,delegate{Opacity=Opacity>.94?.62:Opacity>.78?.98:.83;glass.Text=Math.Round(Opacity*100)+"%";});
 Region=new Region(Round());MouseDown+=Drag;
 foreach(Control c in Controls){if(c is Label){c.BackColor=Color.Transparent;c.MouseDown+=Drag;}else c.BackColor=Color.FromArgb(55,255,255,255);}
 Reset();timer.Interval=500;timer.Tick+=delegate{Tick();};
 Shown+=delegate{
 var d=new Data{attr=19,size=16,ptr=Marshal.AllocHGlobal(16)};
 try{Marshal.StructureToPtr(new Accent{state=3},d.ptr,false);SetWindowCompositionAttribute(Handle,ref d);}catch(EntryPointNotFoundException){}finally{Marshal.FreeHGlobal(d.ptr);}
 if(!RegisterRawInputDevices(new[]{new Device{page=1,usage=6,flags=256,target=Handle},new Device{page=1,usage=2,flags=256,target=Handle}},2,(uint)Marshal.SizeOf(typeof(Device)))){MessageBox.Show("Нет доступа к счётчику клавиатуры");Close();}else timer.Start();};}
 void Reset(){held.Clear();Array.Clear(bins,0,10);Array.Clear(mouse,0,10);clicks=hits=peak=0;Tick();}
 void Test(){Show();Application.DoEvents();if(!timer.Enabled)throw new Exception();clicks=25;hits=25;Tick();if(value.Text!="100%")throw new Exception();for(int i=0;i<10;i++)Tick();if(value.Text!="0%")throw new Exception();}
#endif
}