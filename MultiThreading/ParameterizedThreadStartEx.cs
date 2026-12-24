using System;
using System.Numerics;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Please enter the target number:");

        object? target = Console.ReadLine();

        ParameterizedThreadStart parameterizedThread =
            new ParameterizedThreadStart(Numbers.PrintNumbers);
        Thread T1 = new Thread(parameterizedThread);

        T1.Start(target);

        Console.ReadLine();
    }

}


class Numbers
{
    public static void PrintNumbers(object target)
    {
        int number = 0;

        if(int.TryParse(target.ToString(),out number))
        {
            for (int i = 0; i <= number; i++)
            {
                Console.WriteLine(i);
            }
        }
    }
}

//Please enter the target number:
//20
//0
//1
//2
//3
//4
//5
//6
//7
//8
//9
//10
//11
//12
//13
//14
//15
//16
//17
//18
//19
//20
