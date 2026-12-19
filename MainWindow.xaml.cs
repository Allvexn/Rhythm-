using System.Windows;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.IO;
using System.Text.Json;
namespace RhythmPlus;
public partial class MainWindow : Window {
 [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr hwnd,uint affinity);
 [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
 readonly System.Windows.Threading.DispatcherTimer timer=new(){Interval=TimeSpan.FromMilliseconds(20)};
 bool running,previous,ready;
 static string SettingsPath=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RhythmPlus","settings.json");
 public MainWindow(){InitializeComponent(); try{if(File.Exists(SettingsPath)) Offset.Value=JsonSerializer.Deserialize<int>(File.ReadAllText(SettingsPath));}catch{} ready=true;
 SourceInitialized+=(_,_)=>SetWindowDisplayAffinity(new WindowInteropHelper(this).Handle,0x11);
 timer.Tick+=(_,_)=>{bool down=(GetAsyncKeyState(0x2D)&0x8000)!=0;if(down&&!previous){running=!running;Status.Text=running?"Running • detector not implemented":"Stopped • INSERT to toggle";}previous=down;};timer.Start();
 Closed+=(_,_)=>timer.Stop();
 }
 void OffsetChanged(object sender,RoutedPropertyChangedEventArgs<double> e){if(!ready)return;OffsetLabel.Text=$"Offset: {(int)Offset.Value} ms";try{Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);File.WriteAllText(SettingsPath,JsonSerializer.Serialize((int)Offset.Value));}catch{}}
 async void UpdateClick(object sender,RoutedEventArgs e){try{VersionLabel.Text="Checking releases…";VersionLabel.Text=await Updater.CheckAsync();}catch(Exception ex){VersionLabel.Text="Update check failed";MessageBox.Show(ex.Message,"Rhythm+");}}
}
