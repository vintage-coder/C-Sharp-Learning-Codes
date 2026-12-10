using System;
using System.Threading.Tasks;
using static System.Console;
using static System.Threading.Thread;
using System.Threading.Tasks.Dataflow;

class Program
{
   
    static async Task Main()
    {
        var options = new ExecutionDataflowBlockOptions
        {
            MaxDegreeOfParallelism=3
        };

        var actionBlock = new ActionBlock<int>(async id =>
        {
            WriteLine($"Started: {id}");
            await Task.Delay(2000);
            WriteLine($"Completed: {id}");
        },options);

        for (int i = 1; i <=5; i++)
        {
            await actionBlock.SendAsync(i);
        }

        actionBlock.Complete();

        await actionBlock.Completion;

        Console.ReadKey();
    }
    
}

//Started: 2
//Started: 3
//Started: 1
//Completed: 2
//Completed: 3
//Completed: 1
//Started: 4
//Started: 5
//Completed: 5
//Completed: 4
