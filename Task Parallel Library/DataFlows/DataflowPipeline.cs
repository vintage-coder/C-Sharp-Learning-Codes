using System;
using System.Threading.Tasks;
using static System.Console;
using static System.Threading.Thread;
using System.Threading.Tasks.Dataflow;

class Program
{
   
    static async Task Main()
    {
        //Block 1: Transform input
        var squareBlock = new TransformBlock<int, int>
            (number => number * number);

        //Block 2: Display Block
        var displayBlock = new ActionBlock<int>(
            result => Console.WriteLine($"Result: {result}"));
        //Connect Block
        squareBlock.LinkTo(displayBlock, new DataflowLinkOptions
        {
            PropagateCompletion = true
        });

        //send input
        for (int i = 1; i <=5; i++)
        {
            await squareBlock.SendAsync(i);
        }

        //complete pipeline
        squareBlock.Complete();

        // wait for all blocks to finish
        await displayBlock.Completion;

        Console.ReadKey();
    }
    
}

//Result: 1
//Result: 4
//Result: 9
//Result: 16
//Result: 25
