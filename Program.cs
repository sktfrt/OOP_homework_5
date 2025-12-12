using System;
using System.Diagnostics;
using System.Threading;


namespace GCExperiment;

class Program
{
    static void Main()
    {
        var sw = Stopwatch.StartNew();

        const int count = 10000;

        for (int i = 0; i <= count; i++)
        {
            new HeavyObject(i, count);
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();

        sw.Stop();

        Console.WriteLine("\nОчистка завершена!");
        Console.WriteLine($"Finalized objects: {HeavyObject.FinalizedCount}");
        Console.WriteLine($"Time: {sw.ElapsedMilliseconds} ms");
    }
}