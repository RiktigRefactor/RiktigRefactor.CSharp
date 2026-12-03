using System;

class Program
{
    static int Compute() => 1;

    static void Main()
    {
        var x = /*|*/Compute();
        if (x != 1)
        {
            throw new Exception("x");
        }
    }
}
