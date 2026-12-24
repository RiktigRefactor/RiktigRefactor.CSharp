using System;

class Program
{
    static int Length(System.ReadOnlySpan<char> text) => text.Length;

    static void Main()
    {
        var length = Length(/*[*/"abc".AsSpan()/*]*/);
        if (length != 3)
        {
            throw new System.Exception("The span has 3 characters.");
        }
    }
}
