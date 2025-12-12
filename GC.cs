using System;
using System.Diagnostics;
using System.Threading;

namespace GCExperiment;

public class HeavyObject
{
    private byte[] data = new byte[1_000_000];
    private int Id;
    private int Count;

    public HeavyObject(int id, int count)
    {
        Id = id;
        Count = count;
    }

    public static int FinalizedCount = 0;

    ~HeavyObject()
    {
        Interlocked.Increment(ref FinalizedCount);
        ProgressBar();
    }

    private void ProgressBar()
    {
        int percent = (HeavyObject.FinalizedCount * 100) / Count;
        Console.CursorLeft = 0;
        Console.Write("[");
        Console.Write(new string('#', percent / 2));
        Console.Write(new string('-', 50 - percent / 2));
        Console.Write($"] {percent}% ({HeavyObject.FinalizedCount}/{Count})");
    }
}