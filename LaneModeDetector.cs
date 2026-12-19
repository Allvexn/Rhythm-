using System.Drawing;
namespace RhythmPlus;

public static class LaneModeDetector
{
    public static int? Detect(Bitmap frame)
    {
        if(frame.Width<240||frame.Height<160)return null;
        var edge=new double[frame.Width];
        int rows=0;
        for(int y=(int)(frame.Height*.12);y<(int)(frame.Height*.82);y+=3)
        {
            rows++;
            for(int x=2;x<frame.Width-2;x++)
            {
                var a=frame.GetPixel(x-1,y);var b=frame.GetPixel(x+1,y);
                int ga=(a.R*30+a.G*59+a.B*11)/100;
                int gb=(b.R*30+b.G*59+b.B*11)/100;
                edge[x]+=Math.Abs(gb-ga);
            }
        }
        if(rows==0)return null;
        for(int x=0;x<edge.Length;x++)edge[x]/=rows;
        var candidates=new List<(int lanes,double score)>();
        for(int lanes=4;lanes<=8;lanes++)
        {
            double boundary=0,centres=0;
            for(int lane=1;lane<lanes;lane++)boundary+=Peak(edge,(int)Math.Round(frame.Width*lane/(double)lanes));
            for(int lane=0;lane<lanes;lane++)centres+=Peak(edge,(int)Math.Round(frame.Width*(lane+.5)/lanes));
            candidates.Add((lanes,boundary/(lanes-1)-centres/lanes));
        }
        var ordered=candidates.OrderByDescending(x=>x.score).ToArray();
        return ordered[0].score>=8&&ordered[0].score-ordered[1].score>=1.0?ordered[0].lanes:null;
    }
    private static double Peak(double[] values,int center)
    {
        double peak=0;
        for(int x=Math.Max(0,center-2);x<=Math.Min(values.Length-1,center+2);x++)peak=Math.Max(peak,values[x]);
        return peak;
    }
}
