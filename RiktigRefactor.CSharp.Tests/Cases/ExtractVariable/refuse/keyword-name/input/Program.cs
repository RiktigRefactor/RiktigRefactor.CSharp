using System;

class Program
{
    static int Compute() => 2;

    static void Main()
    {
        var result = /*[*/Compute()/*]*/ + 1;
        if (result != 3)
        {
            throw new Exception("Expected 3.");
        }
    }
}
