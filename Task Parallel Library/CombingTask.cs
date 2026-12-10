using System;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Console;
using static System.Threading.Thread;

class Program
{
    static int TaskMethod(string name,int seconds)
    {
        WriteLine($"Task {name} is running on a thread id "+
            $"{CurrentThread.ManagedThreadId} .Is thread Pool thread: "+
            $"{CurrentThread.IsThreadPoolThread}");

        Sleep(TimeSpan.FromSeconds(seconds));

        return 42 * seconds;
     }

    static void  Main()
    {
        var firstTask = new Task<int>(() => TaskMethod("First Task", 3));
        var secondTask = new Task<int>(() => TaskMethod("Second Task", 2));

        firstTask.ContinueWith(t => WriteLine($"The first answer is {t.Result}. Thread ID "
            + $"{CurrentThread.ManagedThreadId}, is thread pool thread: "+
            $"{CurrentThread.IsThreadPoolThread}"),
            TaskContinuationOptions.OnlyOnRanToCompletion);

        firstTask.Start();
        secondTask.Start();

        Sleep(TimeSpan.FromSeconds(4));

        Task continuation = secondTask.ContinueWith(
            t => WriteLine($"The Second answer is {t.Result}. Thread id " +
            $"{CurrentThread.ManagedThreadId}, is thread pool thread: "+
            $"{CurrentThread.IsThreadPoolThread}"),
            TaskContinuationOptions.OnlyOnRanToCompletion |
            TaskContinuationOptions.ExecuteSynchronously);

        continuation.GetAwaiter().OnCompleted(() =>
            WriteLine($"Continuation Task Completed! Thread id " +
            $"{CurrentThread.ManagedThreadId}, Is thread Pool thread: " +
            $"{CurrentThread.IsThreadPoolThread}"));

        Sleep(TimeSpan.FromSeconds(2));
        WriteLine();


        firstTask = new Task<int>(() =>
        {
            var innerTask = Task.Factory.StartNew(() =>
            TaskMethod("Second Task", 5),
            TaskCreationOptions.AttachedToParent);

            innerTask.ContinueWith(t => TaskMethod("Third Task", 2),
                TaskContinuationOptions.AttachedToParent);

            return TaskMethod("First Task", 2);
        });


        firstTask.Start();

        while(!firstTask.IsCompleted)
        {
            WriteLine(firstTask.Status);
            Sleep(TimeSpan.FromSeconds(0.5));
        }

        WriteLine(firstTask.Status);

        Sleep(TimeSpan.FromSeconds(10));
        Console.ReadKey();

    }
    
}

//Task First Task is running on a thread id 4 .Is thread Pool thread: True
// Task Second Task is running on a thread id 5 .Is thread Pool thread: True
// The first answer is 126. Thread ID 5, is thread pool thread: True
// The Second answer is 84. Thread id 1, is thread pool thread: False
// Continuation Task Completed! Thread id 5, Is thread Pool thread: True

// Running
// Task Second Task is running on a thread id 4 .Is thread Pool thread: True
// Task First Task is running on a thread id 5 .Is thread Pool thread: True
// Running
// Running
// Running
// WaitingForChildrenToComplete
// WaitingForChildrenToComplete
// WaitingForChildrenToComplete
// WaitingForChildrenToComplete
// WaitingForChildrenToComplete
// WaitingForChildrenToComplete
// Task Third Task is running on a thread id 5 .Is thread Pool thread: True
// WaitingForChildrenToComplete
// WaitingForChildrenToComplete
// WaitingForChildrenToComplete
// WaitingForChildrenToComplete
// RanToCompletion




