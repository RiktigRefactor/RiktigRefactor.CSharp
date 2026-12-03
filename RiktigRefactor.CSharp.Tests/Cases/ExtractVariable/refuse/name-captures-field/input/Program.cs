using System;

class Program
{
    static int Total = 100;

    static int Compute() => 1;

    static void Main()
    {
        int sum;
        sum = /*[*/Compute()/*]*/ + Total;
        if (sum != 101)
        {
            throw new Exception($"Expected 101 but got {sum}.");
        }
    }
}
