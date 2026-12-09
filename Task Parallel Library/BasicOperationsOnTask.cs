using System;
using System.Threading.Tasks;
using static System.Console;
using static System.Threading.Thread;

class Program
{
    static int TaskMethod(string name)
    {
        WriteLine($"Task {name} is running on a thread id "+
            $"{CurrentThread.ManagedThreadId}. Is thread pool thread: "+
            $"{CurrentThread.IsThreadPoolThread}");
        Sleep(TimeSpan.FromSeconds(2));

        return 42;
    }
    static Task<int> CreateTask(string name)
    {
        return new Task<int>(() => TaskMethod(name));
    }

    static void  Main()
    {
        TaskMethod("Main Thread Task");  //Note: It is not thread pool thread.It is executed
                                         //synchronously,providing information about main thread

        Task<int> task = CreateTask("Task 1");

        task.Start();
        int result = task.Result;
        WriteLine($"Result is: {result}");

        task = CreateTask("Task 2");
        task.RunSynchronously(); //Note: To Force task to run on
                                 //Main thread not thread pool
        result = task.Result;
        WriteLine($"Result is: {result}");

        task = CreateTask("Task 3");
        WriteLine(task.Status);
        task.Start();

        while(!task.IsCompleted)
        {
            WriteLine(task.Status);
            Sleep(TimeSpan.FromSeconds(0.5));
        }

        WriteLine(task.Status);

        result = task.Result;
        WriteLine($"Result is: {result}");

        Console.ReadKey();

    }
    
}


//Task Task 1 is running on a thread id 4. Is thread pool thread: True
//Result is: 42
//Task Task 2 is running on a thread id 1. Is thread pool thread: False
//Result is: 42
//Created
//Running
//Task Task 3 is running on a thread id 4. Is thread pool thread: True
//Running
//Running
//Running
//RanToCompletion
//Result is: 42
