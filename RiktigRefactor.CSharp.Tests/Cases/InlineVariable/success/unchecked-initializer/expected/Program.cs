using System;

class Program
{
    static int Largest() => int.MaxValue;

    static void Main()
    {
        var text = (unchecked(Largest() + 1)) + "";
        if (text != "-2147483648")
        {
            throw new Exception("Expected the sum to wrap around.");
        }
    }
}
