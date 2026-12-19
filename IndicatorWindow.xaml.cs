using System.Windows;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Windows.Input;
namespace RhythmPlus;
public partial class IndicatorWindow : Window
{
    [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr hwnd,uint affinity);
    public IndicatorWindow()
    {
        InitializeComponent();
        var area=SystemParameters.WorkArea;
        Left=area.Right-Width-18;Top=area.Bottom-Height-18;
        SourceInitialized+=(_,_)=>SetWindowDisplayAffinity(new WindowInteropHelper(this).Handle,0x11);
        MouseLeftButtonDown+=(_,_)=>{try{DragMove();}catch{}};
    }
    public void SetState(bool active)=>StateText.Text=active?"R+ • RUNNING":"R+ • STOPPED";
}