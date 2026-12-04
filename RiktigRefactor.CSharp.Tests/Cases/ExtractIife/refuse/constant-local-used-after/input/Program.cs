using System;

class Program
{
    static void Main()
    {
        /*[*/const string prefix = "a";
        Console.WriteLine(prefix);/*]*/
        object whole = "ab";
        object joined = prefix + "b";
        Console.WriteLine(ReferenceEquals(whole, joined));
    }
}
