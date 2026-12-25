using System;
using System.Numerics;
using System.Threading.Tasks;

class Program
{
    public static void PrintSumOfNumbers(int sum)
    {
        Console.WriteLine("Sum of Numbers is {0}", sum);
    }

    static void Main()
    {
        Console.WriteLine("Please Enter the target Number:");
        //int target = Int32.Parse(Console.ReadLine());
        

        if (Int32.TryParse(Console.ReadLine(),out int target))
        {
            Console.WriteLine($"Number: {target}");
        }
        else
        {
            Console.WriteLine("Invalid number");
        }

        SumOfNumbersCallBack callBackMethod =
            new SumOfNumbersCallBack(PrintSumOfNumbers);

        Numbers numbers = new Numbers(target, callBackMethod);

        Thread T1 = new Thread(new ThreadStart(numbers.ComputeSumOfNumbers));
        T1.Start();

        Console.ReadLine();
    }

}

public delegate void SumOfNumbersCallBack(int sumOfNumbers);

class Numbers
{
    private int _target;
    SumOfNumbersCallBack _callback;

    public Numbers(int target, SumOfNumbersCallBack callback)
    {
        this._target = target;
        this._callback = callback;
    }

    public void ComputeSumOfNumbers()
    {
        int sum = 0;

        for (int i = 1; i <= _target; i++)
        {
            sum = sum + i;
        }
        if (_callback!=null)
        {
            _callback(sum);
        }
    }
}


