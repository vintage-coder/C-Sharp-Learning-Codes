using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Numbers numbers = new Numbers();

        Thread T1 = new Thread(numbers.PrintNumbers); // using class instances

        //Thread T1 = new Thread(delegate()
        //            { Numbers.PrintNumbers(); });  //using delegate initiating thread

        //Thread T1 = new Thread(()=>Numbers.PrintNumbers()); //using lampda function

        //Thread T1 = new Thread(Numbers.PrintNumbers); // without ThreadStart
        //Thread T1 = new Thread(new ThreadStart(Numbers.PrintNumbers)); with threadstart delegate
        T1.Start();

        Console.ReadLine();
    }

}


class Numbers
{
    public void PrintNumbers()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(i);
        }
    }
    //public static void PrintNumbers()
    //{
    //    for (int i = 0; i < 10; i++)
    //    {
    //        Console.WriteLine(i);
    //    }
    //}
}
