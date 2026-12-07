using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Starting Work");

        await Task.Run(() =>
        {
            Task.Delay(1000).Wait();
            Console.WriteLine("Background task finished");
        });

        Console.WriteLine("Main Method Completed...");
    }
}
