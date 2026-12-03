using System;

class Program
{
    static void Main()
    {
        var original = 1;
        var /*|*/copy = original;
        original = 9;
        var sum = copy + original;
        if (sum != 10)
        {
            throw new Exception("sum " + sum);
        }
    }
}
