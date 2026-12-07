using System;
using System.Collections;
using System.Text;

public class Program
{
    static bool IsBalanced(string input)
    {
        Stack<char> stack = new Stack<char>();

        Dictionary<char, char> brackets = new Dictionary<char, char>
        {
            {')','(' },
            {']','[' },
            {'}','{' }
        };

        foreach(char ch in input)
        {
            if (ch=='(' || ch=='{' || ch=='[')
            {
                stack.Push(ch);
            }
            else if(ch == ')' || ch == '}' || ch == ']')
            {
                if ((stack.Count == 0) || stack.Pop() != brackets[ch])
                    return false;
            }
        }
        
        return stack.Count == 0;
    }

    public static void Main(string[] args)
    {
        string input = "{({[]})}"; //input string

        //Balanced Paranthesis using string
        Console.WriteLine(IsBalanced("{[()]}")); // True
        Console.WriteLine(IsBalanced("{[(])}")); // False
        Console.WriteLine(IsBalanced("(()"));    // False
        Console.ReadKey();
    }   
}
