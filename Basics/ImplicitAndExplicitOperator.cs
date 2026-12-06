using System;
using System.Collections;
using System.Text;


public class Fahrenheit
{
    public double Value { get; set; }

    //public static Fahrenheit ConvertToFahrenheit(Celsius c)
    //{
    //    double f = ((c.Value*9) / 5) + 32;
    //    return new Fahrenheit() { Value=f};
    //}
    //public static explicit operator Fahrenheit(Celsius c)
    //{
    //    double f = ((c.Value * 9) / 5) + 32;
    //    return new Fahrenheit() { Value = f };
    //}

    //public static explicit operator Celsius(Fahrenheit f)
    //{
    //    double c = (f.Value - 32) * 5 / 9;
    //    return new Celsius() { Value = c };
    //}

    public static explicit operator Fahrenheit(Celsius c)
    {
        double f = ((c.Value * 9) / 5) + 32;
        return new Fahrenheit() { Value = f };
    }

    public static explicit operator Celsius(Fahrenheit f)
    {
        double c = (f.Value - 32) * 5 / 9;
        return new Celsius() { Value = c };
    }
}

public class Celsius
{
    public double Value { get; set; }

    //public static Celsius ConvertToCelsius(Fahrenheit f)
    //{
    //    double c = (f.Value - 32)*5/9;
    //    return new Celsius() { Value = c };
    //}
}


public class Program
{
    // integer array
    public static int[] intArray = { 10, 20, 10, 30, 20, 40 };
   
    public static void Main(string[] args)
    {
        Fahrenheit fahrenheit = new Fahrenheit() { Value = 100 };
        Console.WriteLine($"The Starting Fahrenheitvalue is:  {fahrenheit.Value}");

        //Celsius celsius = Celsius.ConvertToCelsius(fahrenheit);
        //Celsius celsius = (Celsius)fahrenheit;
        Celsius celsius = (Celsius)fahrenheit;
        Console.WriteLine($"The Celsius value is:  {celsius.Value}");

        //Fahrenheit newfahrenheit = Fahrenheit.ConvertToFahrenheit(celsius)
        //Fahrenheit newfahrenheit = (Fahrenheit)celsius;
        Fahrenheit newfahrenheit = (Fahrenheit)celsius;
        Console.WriteLine($"The new Fahrenheit value is:  {newfahrenheit.Value}");

        Console.ReadKey();
    }   
}
