using System;
using System.Threading.Tasks;
using static System.Console;
using static System.Threading.Thread;
using System.Threading.Tasks.Dataflow;

class Program
{
   
    static async Task Main()
    {
        var actionBlock = new ActionBlock<int>(id => {
            Console.WriteLine($"Processing Customer: {id}");
        });

        //send data
        for (int i = 1; i <=5; i++)
        {
            await actionBlock.SendAsync(i);
        }

        // Tell the block no more data is coming
        actionBlock.Complete();

        // Wait until all data is processed
        await actionBlock.Completion;

        Console.WriteLine("All Customers processed!");
        WriteLine($"Processor Count:{Environment.ProcessorCount}"); // getting the processor count
        Console.ReadKey();
    }
    
}


//Processing Customer: 2
//Processing Customer: 3
//Processing Customer: 4
//Processing Customer: 5
//All Customers processed!
//Processor Count:6
