using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("----- SYNC EXECUTION -----");
        RunSync();
        Console.WriteLine("----- ASYNC EXECUTION -----");
        RunAsync();
        Console.ReadLine();
    }

    static void RunSync()
    {
        var sw = Stopwatch.StartNew();
        Method1();
        Method2();
        Method3();
        sw.Stop();
        Console.WriteLine($"Total sync time: {sw.ElapsedMilliseconds} ms");
    }

    static async Task RunAsync()
    {
        var sw = Stopwatch.StartNew();
        var task1 = Method1Async();
        var task2 = Method2Async();
        var task3 = Method3Async();
        await Task.WhenAll(task1, task2, task3);
        sw.Stop();
        Console.WriteLine($"Total Async time: {sw.ElapsedMilliseconds} ms");
    }

    static void Method1()
    {
        Console.WriteLine("Method 1 started (3 sec)");
        Thread.Sleep(3000);
        Console.WriteLine("Method1 Completed");
    }

    static void Method2()
    {
        Console.WriteLine("Method 2 started (4 sec)");
        Thread.Sleep(4000);
        Console.WriteLine("Method2 Completed");
    }

    static void Method3()
    {
        Console.WriteLine("Method 3 started (7 sec)");
        Thread.Sleep(7000);
        Console.WriteLine("Method3 Completed");
    }

    static async Task Method1Async()
    {
        Console.WriteLine("Method1Async started (3 sec)");
        await Task.Delay(3000);
        Console.WriteLine("Method1Async Completed");
    }
    static async Task Method2Async()
    {
        Console.WriteLine("Method2Async started (4 sec)");
        await Task.Delay(4000);
        Console.WriteLine("Method2Async Completed");
    }
    static async Task Method3Async()
    {
        Console.WriteLine("Method3Async started (7 sec)");
        await Task.Delay(7000);
        Console.WriteLine("Method3Async Completed");
    }
}