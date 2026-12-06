using System;
using System.Collections;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;


public class Program
{
    public static String string1 = "Hello,World";

    public static void Main(string[] args)
    {
        Char[] charArray = string1.ToCharArray();
        
        int StrLength = charArray.Length;
        //int i = 0, j=StrLength-1;

        for (int i = 0, j = StrLength - 1; i < j; i++, j--)  //ForLoop Challenges
        {
            char temp = charArray[i];
            charArray[i] = charArray[j];
            charArray[j] = temp;
        }

        //while (i<j)        ////WhileLoop Challenges
        //{
        //    char temp = charArray[i];
        //    charArray[i] = charArray[j];
        //    charArray[j] = temp;
        //    i++;
        //    j--;
        //}

        String result = new String(charArray);

        Console.WriteLine($"The reversed string is:{result}"); //interpolated string
        
        Console.ReadKey();
    }   
}
