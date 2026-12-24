using System;

class Program
{
    static int Largest() => int.MaxValue;

    static void Main()
    {
        var thrown = false;
        try
        {
            var /*|*/next = Largest() + 1;
            checked
            {
                Console.Write(next > 0 ? "" : "");
            }
        }
        catch (OverflowException)
        {
            thrown = true;
        }

        if (thrown)
        {
            throw new Exception("Expected the sum to wrap around.");
        }
    }
}
