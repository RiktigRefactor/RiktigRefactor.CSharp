using System;

class Program
{
    const int Limit = 10;

    static void Main()
    {
        var /*|*/max = Limit;
        var sum = max + max;
        if (sum != 20)
        {
            throw new Exception("sum " + sum);
        }
    }
}
