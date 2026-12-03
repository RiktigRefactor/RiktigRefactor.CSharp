using System;

class Program
{
    const int Limit = 10;

    static void Main()
    {
        var sum = Limit + Limit;
        if (sum != 20)
        {
            throw new Exception("sum " + sum);
        }
    }
}
