using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Interop;
using System.Runtime.InteropServices;
namespace RhythmPlus;

public sealed class PlayfieldSelector : Window
{
    [DllImport("user32.dll")] private static extern bool SetWindowDisplayAffinity(IntPtr hwnd,uint affinity);
    private Point? start;
    private Rect selection;
    public Rect SelectedRegion => selection;
    public PlayfieldSelector()
    {
        WindowStyle=WindowStyle.None; AllowsTransparency=true; Background=new SolidColorBrush(Color.FromArgb(70,0,0,0));
        Topmost=true; ShowInTaskbar=false; Cursor=Cursors.Cross;
        Left=SystemParameters.VirtualScreenLeft; Top=SystemParameters.VirtualScreenTop;
        Width=SystemParameters.VirtualScreenWidth; Height=SystemParameters.VirtualScreenHeight;
        SourceInitialized+=(_,_)=>SetWindowDisplayAffinity(new WindowInteropHelper(this).Handle,0x11);
        MouseLeftButtonDown+=Down; MouseMove+=Move; MouseLeftButtonUp+=Up;
        KeyDown+=(_,e)=>{if(e.Key==Key.Escape){DialogResult=false;Close();}};
    }
    private void Down(object sender,MouseButtonEventArgs e){start=e.GetPosition(this);CaptureMouse();InvalidateVisual();}
    private void Move(object sender,MouseEventArgs e){if(start is not null)InvalidateVisual();}
    private void Up(object sender,MouseButtonEventArgs e)
    {
        if(start is null)return;var end=e.GetPosition(this);ReleaseMouseCapture();
        var left=Math.Min(start.Value.X,end.X);var top=Math.Min(start.Value.Y,end.Y);
        selection=new Rect(Left+left,Top+top,Math.Abs(end.X-start.Value.X),Math.Abs(end.Y-start.Value.Y));
        if(selection.Width>=100&&selection.Height>=150)DialogResult=true;else DialogResult=false;
        Close();
    }
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);
        if(start is not null)
        {
            var p=Mouse.GetPosition(this);var r=new Rect(start.Value,p);
            dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(35,110,84,181)),new Pen(Brushes.MediumPurple,2),r);
        }
        var hint=new FormattedText("Drag to select the note lanes • Esc to cancel",System.Globalization.CultureInfo.CurrentCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),20,Brushes.White,VisualTreeHelper.GetDpi(this).PixelsPerDip);
        dc.DrawText(hint,new Point(24,24));
    }
}
