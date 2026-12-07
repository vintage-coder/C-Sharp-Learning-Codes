using System;
using System.Threading.Tasks;
using System.Threading;

class Program
{
    static void PrintNumbers()
    {
        for (int i = 0; i <= 5; i++)
        {
            Console.WriteLine($"Thread 1 (Numbers) {i}");
            Thread.Sleep(500); //pause for 0.5 ms to stimulate
        }
    }
    static void PrintCharacters()
    {
        for (char c = 'A'; c <= 'E'; c++)
        {
            Console.WriteLine($"Thread 2 (Letters) {c}");
            Thread.Sleep(500); //pause for 0.5 ms to stimulate
        }
    }
    static void Main()
    {
        Thread thread1 = new Thread(PrintNumbers);
        Thread thread2 = new Thread(PrintCharacters);

        thread1.Start();
        thread2.Start();


        thread1.Join();
        thread2.Join();

        Console.WriteLine("Both Threads have finished");
    }
}
