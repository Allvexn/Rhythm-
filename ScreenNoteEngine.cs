using System.Drawing;
namespace RhythmPlus;

public sealed class ScreenNoteEngine : IDisposable
{
    private readonly Rectangle region;
    private readonly int laneCount;
    private readonly int offsetMs;
    private readonly ushort[] keys;
    private readonly bool[] held;
    private CancellationTokenSource? cancellation;
    public event Action<string>? StatusChanged;
    public ScreenNoteEngine(Rectangle playfield,int lanes,int offset)
    {
        if(lanes is <4 or >8)throw new ArgumentOutOfRangeException(nameof(lanes));
        if(playfield.Width<100||playfield.Height<150)throw new ArgumentException("Select the complete note playfield.");
        region=playfield;laneCount=lanes;offsetMs=offset;keys=KeyMap.ForMode(lanes);held=new bool[lanes];
    }
    public void Start(){if(cancellation is not null)return;cancellation=new CancellationTokenSource();_=RunAsync(cancellation.Token);}
    public void Stop(){cancellation?.Cancel();ReleaseAll();}
    private async Task RunAsync(CancellationToken token)
    {
        StatusChanged?.Invoke("Running • screen detector active");
        try
        {
            using var timer=new PeriodicTimer(TimeSpan.FromMilliseconds(8));
            while(await timer.WaitForNextTickAsync(token))
            {
                using var frame=new Bitmap(region.Width,region.Height);
                using(var graphics=Graphics.FromImage(frame))graphics.CopyFromScreen(region.Location,System.Drawing.Point.Empty,region.Size);
                int hitY=(int)(region.Height*0.86);
                var notes=new bool[laneCount];
                for(int lane=0;lane<laneCount;lane++)
                {
                    int x0=(int)(lane*region.Width/(double)laneCount+region.Width/(double)laneCount*.20);
                    int x1=(int)((lane+1)*region.Width/(double)laneCount-region.Width/(double)laneCount*.20);
                    notes[lane]=HasNoteAtLine(frame,x0,x1,hitY);
                }
                // Apply the configured timing correction once per frame so chords remain simultaneous.
                if(offsetMs!=0&&notes.Where((note,i)=>note&&!held[i]).Any())await Task.Delay(Math.Abs(offsetMs),token);
                for(int lane=0;lane<laneCount;lane++)
                {
                    if(notes[lane]&&!held[lane]){InputSender.SetKey(keys[lane],true);held[lane]=true;}
                    else if(!notes[lane]&&held[lane]){InputSender.SetKey(keys[lane],false);held[lane]=false;}
                }
                if(offsetMs<0&&notes.Where((note,i)=>note&&!held[i]).Any())await Task.Delay(-offsetMs,token);
            }
        }
        catch(OperationCanceledException){}
        catch(Exception ex){StatusChanged?.Invoke("Detector error: "+ex.Message);cancellation?.Cancel();}
        finally{ReleaseAll();}
    }
    private static bool HasNoteAtLine(Bitmap bitmap,int x0,int x1,int y)
    {
        int hits=0,maxRun=0;
        for(int yy=Math.Max(0,y-2);yy<=Math.Min(bitmap.Height-1,y+2);yy+=2)
        {
            int run=0;
            for(int x=x0;x<x1;x+=2)
            {
                var c=bitmap.GetPixel(x,yy);
                int max=Math.Max(c.R,Math.Max(c.G,c.B)),min=Math.Min(c.R,Math.Min(c.G,c.B));
                bool colored=max>105&&(max-min)>28;
                if(colored){hits++;run++;maxRun=Math.Max(maxRun,run);}else run=0;
            }
        }
        return hits>=3&&maxRun>=2;
    }
    private void ReleaseAll(){for(int i=0;i<held.Length;i++)if(held[i]){try{InputSender.SetKey(keys[i],false);}catch{}held[i]=false;}}
    public void Dispose(){Stop();cancellation?.Dispose();cancellation=null;}
}

public static class KeyMap
{
    public static ushort[] ForMode(int lanes)=>lanes switch
    {
        4=>new ushort[]{0x44,0x46,0x4A,0x4B},
        5=>new ushort[]{0x44,0x46,0x20,0x4A,0x4B},
        6=>new ushort[]{0x53,0x44,0x46,0x4A,0x4B,0x4C},
        7=>new ushort[]{0x53,0x44,0x46,0x20,0x4A,0x4B,0x4C},
        8=>new ushort[]{0x41,0x53,0x44,0x46,0x4A,0x4B,0x4C,0xBA},
        _=>throw new ArgumentOutOfRangeException(nameof(lanes))
    };
}
