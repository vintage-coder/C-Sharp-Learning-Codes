using System;
using System.Threading.Tasks;
using static System.Console;
using static System.Threading.Thread;

class Program
{
    static void TaskMethod(string name)
    {
        WriteLine($"Task {name} is running on a thread id " +
            $"{CurrentThread.ManagedThreadId}.\n " +
            $"Is thread pool thread: " + $"{CurrentThread.IsThreadPoolThread} \n" +
            $"Thread Name: {CurrentThread.Name} \n");
    }

    static void  Main()
    {

        var t1 = new Task(() => TaskMethod("Task 1"));
        var t2 = new Task(() => TaskMethod("Task 2"));

        Console.WriteLine($"Before Starting Thread 1 : {t1.Status} \n");
        Console.WriteLine($"Before Starting Thread 2 : {t2.Status} \n");

        t2.Start();
        t1.Start();

        Console.WriteLine($"Thread 1 : {t1.Status} \n");
        Console.WriteLine($"Thread 2 : {t2.Status} \n");

        Task.Run(() => TaskMethod("Task 3"));

        Task.Factory.StartNew(() => TaskMethod("Task 4"));
        Task.Factory.StartNew(() => TaskMethod("Task 5"),
            TaskCreationOptions.LongRunning); //Note: LongRunning is not put
                                              //inside the threadpool

        Sleep(TimeSpan.FromSeconds(1));

        Console.ReadKey();

    }  
}

//Before Starting Thread 1 : Created

//Before Starting Thread 2 : Created

//Thread 1 : WaitingToRun

//Thread 2 : WaitingToRun

//Task Task 2 is running on a thread id 4.
// Is thread pool thread: True
//Thread Name: .NET TP Worker

//Task Task 5 is running on a thread id 6.
// Is thread pool thread: False
//Thread Name: .NET Long Running Task

//Task Task 1 is running on a thread id 7.
// Is thread pool thread: True
//Thread Name: .NET TP Worker

//Task Task 4 is running on a thread id 4.
// Is thread pool thread: True
//Thread Name: .NET TP Worker

//Task Task 3 is running on a thread id 8.
// Is thread pool thread: True
//Thread Name: .NET TP Worker


