using System;

class Program
{
    static void Main()
    {
        object whole = "ab";
        object joined = "a" + /*[*/"b"/*]*/;
        Console.WriteLine(ReferenceEquals(whole, joined));
        if (!ReferenceEquals(whole, joined))
            throw new Exception("Constant strings were not joined at compile time");
    }
}
