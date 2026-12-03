using System;

class Program
{
    static void Main()
    {
        var original = 4;
        var sum = original + original;
        if (sum != 8)
        {
            throw new Exception("sum " + sum);
        }
    }
}
