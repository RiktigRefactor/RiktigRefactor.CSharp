using System;

class Program
{
    static void Main()
    {
        object whole = "ab";
        object joined = "a" + /*[*/"b"/*]*/;
        Console.WriteLine(ReferenceEquals(whole, joined));
    }
}
