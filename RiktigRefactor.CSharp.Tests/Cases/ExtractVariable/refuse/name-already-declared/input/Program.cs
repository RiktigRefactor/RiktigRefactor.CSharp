using System;

class Program
{
    static int Compute() => 1;

    static void Main()
    {
        var existing = 5;
        int sum;
        sum = /*[*/Compute()/*]*/ + existing;
        if (sum != 6)
        {
            throw new Exception($"Expected 6 but got {sum}.");
        }
    }
}
