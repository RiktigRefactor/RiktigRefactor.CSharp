using System;

class Program
{
    static void Main()
    {
        var original = 4;
        var copy = original;
        var sum = /*|*/copy + copy;
        if (sum != 8)
        {
            throw new Exception("sum " + sum);
        }
    }
}
