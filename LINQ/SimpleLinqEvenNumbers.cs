using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // 1. Data source
        List<int> numbers = new List<int> { 5, 10, 8, 3, 6, 12 };

        // 2. Method Syntax (most common in C#)
        var evenMethod = numbers
            .Where(n => n % 2 == 0)
            .OrderBy(n => n);

        // 2b. Query Syntax (SQL-like alternative)
        var evenQuery = from n in numbers
                        where n % 2 == 0
                        orderby n
                        select n;

        // 3. Execution (runs when iterated over)
        Console.WriteLine("Result for Method Syntax");

        foreach (int n in evenMethod)
        {
            Console.WriteLine(n); // Output: 6, 8, 10, 12
        }

        Console.WriteLine("Result for Query Syntax");

        foreach (var item in evenQuery)
        {
            Console.WriteLine(item);
        }
    }
}
