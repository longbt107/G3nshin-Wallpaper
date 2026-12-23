using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Xml.Linq;

class Picker : Form {
    static readonly string Root = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string Player = Path.Combine(Root,"frame-tools.exe");
    static readonly string Data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"G3nshinWallpaperSettings");
    static readonly string StateFile = Path.Combine(Data,"displays.xml");
    static readonly string Library = Path.Combine(Data,"Characters");
    static readonly List<string> Files = new List<string>();
    static string LabelFor(string file) {
        if(file.Length==0)return "Off / Tắt";
        if(file==Path.Combine(Root,"Snowfall.mp4"))return "Snowfall / Tuyết rơi";
        return Path.GetFileNameWithoutExtension(file);
    }
    static void Scan() {
        Directory.CreateDirectory(Library);
        Files.Clear(); Files.Add(""); Files.Add(Path.Combine(Root,"Snowfall.mp4"));
        Files.AddRange(Directory.GetFiles(Library,"*.mp4").OrderBy(f=>f,StringComparer.CurrentCultureIgnoreCase));
    }
    void Import(){
        using(var dialog=new OpenFileDialog{Title="Import wallpaper / Nhập hình nền",Filter="MP4 video / Video MP4|*.mp4"}){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            try {
                string dest=Path.Combine(Library,Path.GetFileName(dialog.FileName));
                if(File.Exists(dest)){MessageBox.Show("Name already exists. Rename the new video first. / Tên đã có. Hãy đổi tên video mới trước.");return;}
                string temp=Path.Combine(Library,Guid.NewGuid()+".tmp");
                try{File.Copy(dialog.FileName,temp);File.Move(temp,dest);}finally{if(File.Exists(temp))File.Delete(temp);}
                var pending=choices.ToDictionary(k=>k.Key,k=>Files[k.Value.SelectedIndex]);
                Scan();
                Rebuild(pending);
                status.Text="Imported / Đã nhập: "+LabelFor(dest);
            }catch(Exception ex){MessageBox.Show("Import failed / Nhập thất bại: "+ex.Message);}
        }
    }
    readonly FlowLayoutPanel cards = new FlowLayoutPanel();
    readonly Label status = new Label();
    readonly Dictionary<string,ComboBox> choices = new Dictionary<string,ComboBox>();
    XElement state;
    string topology = "";
    static Screen[] Screens() { return Screen.AllScreens.OrderByDescending(s=>s.Primary).ThenBy(s=>s.DeviceName).ToArray(); }
    static string Describe(Screen s) {return s.DeviceName+" | "+s.Bounds+" | "+(s.Primary?"primary / chính":"secondary / phụ");}
    static string Media(int id, Screen s) {
        return Files[id];
    }
    XElement Entry(string monitor) {
        var e=state.Elements("screen").FirstOrDefault(n=>(string)n.Attribute("name")==monitor);
        if(e==null){e=new XElement("screen",new XAttribute("name",monitor));state.Add(e);}
        return e;
    }
    static Process Running(XElement e) {
        try {
            int pid=(int?)e.Attribute("pid")??0;
            if(pid==0)return null;
            var p=Process.GetProcessById(pid);
            if(p.StartTime.ToUniversalTime().Ticks==(long?)e.Attribute("start") &&
                String.Equals(p.MainModule.FileName,Player,StringComparison.OrdinalIgnoreCase))return p;
            p.Dispose();
        } catch(ArgumentException){} catch(InvalidOperationException){} catch(System.ComponentModel.Win32Exception){}
        return null;
    }
    static void Stop(XElement e) {
        using(var p=Running(e)){if(p!=null){p.Kill();p.WaitForExit(3000);}}
        e.SetAttributeValue("pid",null); e.SetAttributeValue("start",null);
    }
    void Save(){string tmp=StateFile+".tmp";state.Save(tmp);if(File.Exists(StateFile))File.Replace(tmp,StateFile,null);else File.Move(tmp,StateFile);}
    static string Quote(string p){return "\""+p+"\"";}
    void Apply(bool off) {
        try {
            foreach(var s in Screens()){
                if(!choices.ContainsKey(s.DeviceName)){Rebuild();return;}
                var combo=choices[s.DeviceName];if(off)combo.SelectedIndex=0;
                int id=combo.SelectedIndex;
                var e=Entry(s.DeviceName);
                string file=id>0?Media(id,s):"";
                string scale=s.Bounds.Height>s.Bounds.Width?"fit":"fill";
                using(var p=Running(e)){
                    if(p!=null && (string)e.Attribute("file")==file && (string)e.Attribute("geometry")==s.Bounds.ToString())continue;
                }
                Stop(e);e.SetAttributeValue("selected",file);Save();
                if(id==0)continue;
                var start=new ProcessStartInfo(Player,"run-video "+Quote(file)+" --mute --scale "+scale+" --mpv-dll "+Quote(Path.Combine(Root,"libmpv-2.dll"))+" --monitor "+Quote(s.DeviceName));
                start.WorkingDirectory=Root;start.UseShellExecute=false;start.CreateNoWindow=true;
                using(var proc=Process.Start(start)){
                    if(proc.WaitForExit(500))throw new IOException("Player stopped / Trình phát đã dừng: "+s.DeviceName);
                    e.SetAttributeValue("pid",proc.Id);e.SetAttributeValue("start",proc.StartTime.ToUniversalTime().Ticks);
                    e.SetAttributeValue("file",file);e.SetAttributeValue("geometry",s.Bounds.ToString());Save();
                }
            }
            status.Text=off?"Off / Đã tắt.":"Applied / Đã áp dụng.";
        }catch(Exception ex){MessageBox.Show(ex.Message,"G3nshin Wallpaper");}
    }
    void Rebuild(Dictionary<string,string> pending=null){
        var screens=Screens();topology=String.Join(";",screens.Select(Describe));
        if(pending==null)pending=choices.ToDictionary(k=>k.Key,k=>Files[k.Value.SelectedIndex]);
        foreach(var e in state.Elements("screen").Where(e=>!screens.Any(s=>s.DeviceName==(string)e.Attribute("name"))))Stop(e);
        while(cards.Controls.Count>0){var c=cards.Controls[0]; cards.Controls.RemoveAt(0);c.Dispose();}
        choices.Clear();
        foreach(var s in screens){
            var p=new Panel{Width=300,Height=235,Margin=new Padding(8)};
            var title=new Label{Text="Display / Màn "+s.DeviceName.Split('Y').Last()+"   "+s.Bounds.Width+" × "+s.Bounds.Height+(s.Primary?"   (primary / chính)":""),Dock=DockStyle.Top,Height=30};
            var pic=new PictureBox{Top=32,Width=290,Height=155,SizeMode=PictureBoxSizeMode.Zoom};
            var cb=new ComboBox{Top=195,Width=290,DropDownStyle=ComboBoxStyle.DropDownList};
            cb.Items.AddRange(Files.Select(LabelFor).ToArray());choices.Add(s.DeviceName,cb);
            cb.SelectedIndexChanged+=(a,b)=>{var old=pic.Image;int i=cb.SelectedIndex;pic.Image=null;if(i>0){string thumb=Path.ChangeExtension(Files[i],".jpg");if(File.Exists(thumb)){try{using(var im=Image.FromFile(thumb))pic.Image=new Bitmap(im);}catch(ArgumentException){}catch(OutOfMemoryException){}}}if(old!=null)old.Dispose();};
            pic.Disposed+=(a,b)=>{if(pic.Image!=null)pic.Image.Dispose();};
            var e=Entry(s.DeviceName);
            cb.SelectedIndex=Math.Max(0,Files.IndexOf(pending.ContainsKey(s.DeviceName)?pending[s.DeviceName]:(string)e.Attribute("selected")));
            p.Controls.AddRange(new Control[]{title,pic,cb});cards.Controls.Add(p);
        }
        status.Text="Displays / Số màn hình: "+screens.Length;
    }
    void Identify(){foreach(var s in Screens()){var badge=new Form{FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.Manual,ShowInTaskbar=false,TopMost=true,Bounds=new Rectangle(s.Bounds.X+(s.Bounds.Width-150)/2,s.Bounds.Y+(s.Bounds.Height-100)/2,150,100)};
        badge.Controls.Add(new Label{Text=s.DeviceName.Split('Y').Last(),Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleCenter,Font=new Font("Segoe UI",38),BackColor=Color.MidnightBlue,ForeColor=Color.White});
        var timer=new System.Windows.Forms.Timer{Interval=1400};timer.Tick+=(a,b)=>{timer.Dispose();badge.Close();};badge.Show();timer.Start();}}
    Picker(){
        Scan();state=File.Exists(StateFile)?XElement.Load(StateFile):new XElement("displays");
        Text="G3nshin Wallpaper";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterScreen;
        ClientSize=new Size(Math.Min(960,Math.Min(Screen.PrimaryScreen.WorkingArea.Width-30,Math.Max(430,320*Screens().Length+24))),420);
        cards.Dock=DockStyle.Fill;cards.AutoScroll=true;
        var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=145,AutoScroll=true};
        foreach(string text in new[]{"Apply / Áp dụng","All off / Tắt tất cả","Identify / Nhận diện","Import MP4 / Nhập MP4","Tutorial / Hướng dẫn"}){var btn=new Button{Text=text,AutoSize=true,Height=35};bar.Controls.Add(btn);
            if(text.StartsWith("Import"))btn.Click+=(a,b)=>Import();else if(text.StartsWith("Tutorial"))btn.Click+=(a,b)=>Process.Start("notepad.exe",Quote(Path.Combine(Root,"tutorial.md")));else if(text.StartsWith("Identify"))btn.Click+=(a,b)=>Identify();else btn.Click+=(a,b)=>Apply(text.StartsWith("All off"));}
        status.AutoSize=true;status.Margin=new Padding(7,10,0,0);bar.Controls.Add(status);Controls.Add(cards);Controls.Add(bar);Rebuild();
        var timer=new System.Windows.Forms.Timer{Interval=1500};timer.Tick+=(a,b)=>{if(topology!=String.Join(";",Screens().Select(Describe)))Rebuild();};timer.Start();FormClosed+=(a,b)=>timer.Dispose();
    }
    [STAThread] static int Main(string[] args){
        try{
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            if(args.Length==2 && args[0]=="--check"){
                Scan();var lines=new List<string>();foreach(var s in Screens()){lines.Add(Describe(s));for(int i=1;i<Files.Count;i++)if(!File.Exists(Media(i,s)))throw new FileNotFoundException(Media(i,s));}
                using(var picker=new Picker()){if(picker.choices.Count!=lines.Count)throw new Exception("Monitor list mismatch / Danh sách màn hình sai");}
                File.WriteAllLines(args[1],lines);return 0;
            }
            bool fresh;using(var m=new Mutex(true,"Local\\G3nshinWallpaperPublic",out fresh)){if(fresh)Application.Run(new Picker());}
            return 0;
        }catch(Exception ex){if(args.Length==0)MessageBox.Show(ex.Message,"G3nshin Wallpaper");return 1;}
    }
}
