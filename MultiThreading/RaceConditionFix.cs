using System;
using System.Threading.Tasks;
using static System.Console;
using static System.Threading.Thread;


class Program
{
   
    static void Main()
    {
        int Counter = 0;
        object lockObject= new object();

        Parallel.For(0, 1000, i =>
        {
            lock(lockObject)
            {
                Counter++;
            }
            
        });

        Console.WriteLine($"Counter Value: {Counter} ");

        Console.ReadKey();
    }
    
}


//Counter Value: 1000
