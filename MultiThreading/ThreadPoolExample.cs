using System;
using System.Threading.Tasks;
using static System.Console;
using static System.Threading.Thread;

class Program
{
    static void Main()
    {
        Console.WriteLine("Main Thread Started");

        // Queue a task to the thread pool
        ThreadPool.QueueUserWorkItem(PrintNumbers);
        Console.WriteLine($"Max Thread Pool Thread: {ThreadPool.GetMaxThreads}");

        ThreadPool.GetAvailableThreads(
            out int workerThreads,
            out int completionPortThreads);

        Console.WriteLine($"Available Worker Threads: {workerThreads}");
        Console.WriteLine($"Available IO Threads: {completionPortThreads}");

        ThreadPool.GetMaxThreads(
    out int maxWorkerThreads,
    out int maxIOThreads);

        Console.WriteLine($"Max Worker Threads: {maxWorkerThreads}");
        Console.WriteLine($"Max IO Threads: {maxIOThreads}");


        ThreadPool.GetMinThreads(
    out int minWorkerThreads,
    out int minIOThreads);

        Console.WriteLine($"Min Worker Threads: {minWorkerThreads}");
        Console.WriteLine($"Min IO Threads: {minIOThreads}");


        Console.WriteLine("Main Thread Completed");

        for (int i = 0; i < 20; i++)
        {
            Task.Run(() =>
            {
                Console.WriteLine(
                    $"Running on Thread {Thread.CurrentThread.ManagedThreadId}");

                Thread.Sleep(3000);
            });
        }

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"Thread Count         : {ThreadPool.ThreadCount}");
            Console.WriteLine($"Pending Work Items   : {ThreadPool.PendingWorkItemCount}");
            Console.WriteLine($"Completed Work Items : {ThreadPool.CompletedWorkItemCount}");

            Thread.Sleep(1000);
        }

        Console.ReadLine();
    }

    static void PrintNumbers(object state)
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"ThreadPool Thread: {i}");
            Thread.Sleep(1000);
        }
    }
}


//Main Thread Started
//ThreadPool Thread: 1
//Max Thread Pool Thread: <> A{ 0000000a}`2[System.Int32, System.Int32]
//Available Worker Threads: 32766
//Available IO Threads: 1000
//Max Worker Threads: 32767
//Max IO Threads: 1000
//Min Worker Threads: 6
//Min IO Threads: 1
//Main Thread Completed

//Thread Count         : 3
//Pending Work Items   : 19
//Completed Work Items : 0
//Running on Thread 6
//Running on Thread 7
//Running on Thread 8
//Running on Thread 9
//Running on Thread 10
//ThreadPool Thread: 2

//Thread Count         : 6
//Pending Work Items   : 15
//Completed Work Items : 0
//Running on Thread 11
//ThreadPool Thread: 3

//Thread Count         : 8
//Pending Work Items   : 14
//Completed Work Items : 0
//Running on Thread 12
//ThreadPool Thread: 4
//Running on Thread 8
//Running on Thread 6
//Running on Thread 7
//Running on Thread 9
//Running on Thread 10

//Thread Count         : 8
//Pending Work Items   : 8
//Completed Work Items : 5
//Running on Thread 13
//ThreadPool Thread: 5
//Running on Thread 11

//Thread Count         : 9
//Pending Work Items   : 6
//Completed Work Items : 6
//Running on Thread 14
//Running on Thread 4
//Running on Thread 12
//Running on Thread 16
//Running on Thread 8
//Running on Thread 9
