using System;

class Program
{
    static void Main()
    {
        const string prefix = "a";
        object whole = "ab";
        /*[*/object joined = prefix + "b";
        Console.WriteLine(ReferenceEquals(whole, joined));/*]*/
    }
}
