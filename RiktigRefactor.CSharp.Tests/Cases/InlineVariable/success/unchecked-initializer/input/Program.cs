using System;

class Program
{
    static int Largest() => int.MaxValue;

    static void Main()
    {
        var /*|*/next = unchecked(Largest() + 1);
        var text = next + "";
        if (text != "-2147483648")
        {
            throw new Exception("Expected the sum to wrap around.");
        }
    }
}
