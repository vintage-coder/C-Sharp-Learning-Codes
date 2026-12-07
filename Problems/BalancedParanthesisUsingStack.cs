using System;
using System.Collections;
using System.Text;

public class Program
{
    static bool IsBalanced(string input)
    {
        Stack<char> stack = new Stack<char>();

        foreach(char ch in input)
        {
            if (ch=='(' || ch=='{' || ch=='[')
            {
                stack.Push(ch);
            }
            else if(ch == ')' || ch == '}' || ch == ']')
            {
                if (stack.Count == 0)
                    return false;

                char top = stack.Pop();

                if ((ch == ')' && top != '(') || (ch == '}' && top != '{') ||
                    (ch == ']' && top != '['))
                {
                    return false;
                }

            }
        }
        
        return stack.Count == 0;
    }

    public static void Main(string[] args)
    {
        string input = "{({[]})}"; //input string

        //Balanced Paranthesis using string
        if(IsBalanced(input))
        {
            Console.WriteLine("Balanced...");
        }
        else
        {
            Console.WriteLine("UnBalanced...");
        }
        Console.ReadKey();
    }   
}
