using System;

class Program
{
    static void Main()
    {
        var text = new string('x', /*[*/16/*]*/);
        Check(text.Length == 0x10, true);
        Check(text.Length + 1_6, 32);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
