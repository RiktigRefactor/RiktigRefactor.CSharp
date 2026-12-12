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
        if (!ReferenceEquals(whole, joined))
            throw new Exception("Constant strings were not joined at compile time");
    }
}
