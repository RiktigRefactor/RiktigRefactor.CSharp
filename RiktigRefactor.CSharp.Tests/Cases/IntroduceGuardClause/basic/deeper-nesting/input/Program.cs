using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static string Text = "";

    static void Describe(int[] numbers, bool verbose)
    {
        /*|*/if (verbose)
        {
            foreach (var number in numbers)
            {
                switch (number)
                {
                    case 1:
                        Text += "one;";
                        break;
                    default:
                        Text += "many;";
                        break;
                }
            }
        }
    }

    static void Main()
    {
        Describe([1, 2], false);
        Describe([1, 2], true);
        Check(Text, "one;many;");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
