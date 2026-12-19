using System.Windows;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.IO;
using System.Text.Json;

namespace RhythmPlus;

public partial class MainWindow : Window
{
    [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr hwnd,uint affinity);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(System.Drawing.Point point);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr hwnd,uint flags);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hwnd);

    readonly System.Windows.Threading.DispatcherTimer timer=new(){Interval=TimeSpan.FromMilliseconds(10)};
    bool previous,ready,updating;
    System.Drawing.Rectangle? playfield;
    ScreenNoteEngine? engine;
    readonly IndicatorWindow indicator;
    static string SettingsPath=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RhythmPlus","settings.json");
    int LaneCount=>int.Parse(((System.Windows.Controls.ComboBoxItem)ModeCombo.SelectedItem).Content.ToString()![..1]);

    public MainWindow()
    {
        InitializeComponent();
        indicator=new IndicatorWindow();indicator.Show();
        try{if(File.Exists(SettingsPath))Offset.Value=JsonSerializer.Deserialize<int>(File.ReadAllText(SettingsPath));}catch{}
        ready=true;
        VersionLabel.Text=$"Version {Updater.CurrentVersion}";
        SourceInitialized+=(_,_)=>SetWindowDisplayAffinity(new WindowInteropHelper(this).Handle,0x11);
        ModeCombo.SelectionChanged+=(_,_)=>{Mode.Text=$"Mode: {LaneCount}K";if(engine is not null)StopEngine();};
        timer.Tick+=(_,_)=>{bool down=(GetAsyncKeyState(0x2D)&0x8000)!=0;if(down&&!previous)ToggleEngine();previous=down;};
        timer.Start();
        Closed+=(_,_)=>{timer.Stop();StopEngine();indicator.Close();};
    }

    void ToggleEngine()
    {
        if(engine is not null){StopEngine();return;}
        if(playfield is null){Status.Text="Select the playfield first";return;}
        try
        {
            var center=new System.Drawing.Point(playfield.Value.Left+playfield.Value.Width/2,playfield.Value.Top+playfield.Value.Height/2);
            var gameWindow=GetAncestor(WindowFromPoint(center),2);
            if(gameWindow!=IntPtr.Zero)SetForegroundWindow(gameWindow);
            engine=new ScreenNoteEngine(playfield.Value,LaneCount,(int)Offset.Value);
            engine.StatusChanged+=s=>Dispatcher.Invoke(()=>Status.Text=s);
            indicator.SetState(true);
            engine.Start();
        }
        catch(Exception ex){Status.Text="Could not start detector";MessageBox.Show(ex.Message,"Rhythm+");StopEngine();}
    }

    void StopEngine(){engine?.Stop();engine?.Dispose();engine=null;indicator.SetState(false);Status.Text="Stopped • press INSERT to toggle";}

    void SelectPlayfieldClick(object sender,RoutedEventArgs e)
    {
        if(engine is not null)StopEngine();
        var picker=new PlayfieldSelector();
        if(picker.ShowDialog()==true)
        {
            var r=picker.SelectedRegion;
            playfield=new System.Drawing.Rectangle((int)r.X,(int)r.Y,(int)r.Width,(int)r.Height);
            RegionLabel.Text=$"Playfield: {playfield.Value.Width} × {playfield.Value.Height}";
            try
            {
                using var frame=new System.Drawing.Bitmap(playfield.Value.Width,playfield.Value.Height);
                using(var graphics=System.Drawing.Graphics.FromImage(frame))graphics.CopyFromScreen(playfield.Value.Location,System.Drawing.Point.Empty,playfield.Value.Size);
                var detected=LaneModeDetector.Detect(frame);
                if(detected is not null){ModeCombo.SelectedIndex=detected.Value-4;Mode.Text=$"Mode: auto-detected {detected}K";}
                else Mode.Text="Mode: couldn't detect • choose below";
            }
            catch{Mode.Text="Mode: choose lane count below";}
            Status.Text="Ready • press INSERT to toggle";
        }
    }

    void OffsetChanged(object sender,RoutedPropertyChangedEventArgs<double> e)
    {
        if(!ready)return;
        OffsetLabel.Text=$"Timing delay: {(int)Offset.Value} ms";
        try{Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);File.WriteAllText(SettingsPath,JsonSerializer.Serialize((int)Offset.Value));}catch{}
    }

    async void UpdateClick(object sender,RoutedEventArgs e)
    {
        if(updating)return;
        updating=true;UpdateButton.IsEnabled=false;
        try
        {
            VersionLabel.Text="Checking GitHub releases…";
            var progress=new Progress<double>(p=>VersionLabel.Text=$"Downloading update… {p:P0}");
            var result=await Updater.CheckAndInstallAsync(progress);
            VersionLabel.Text=result;
            if(result.StartsWith("Installing",StringComparison.Ordinal))Application.Current.Shutdown();
        }
        catch(Exception ex){VersionLabel.Text="Update failed";MessageBox.Show(ex.Message,"Rhythm+ update",MessageBoxButton.OK,MessageBoxImage.Error);}
        finally{updating=false;UpdateButton.IsEnabled=true;}
    }
}
