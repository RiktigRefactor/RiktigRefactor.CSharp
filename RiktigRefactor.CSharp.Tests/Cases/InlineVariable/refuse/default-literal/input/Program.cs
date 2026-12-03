using System;

class Program
{
    static void Main()
    {
        int /*|*/zero = default;
        var sum = zero + 1;
        if (sum != 1)
        {
            throw new Exception("sum " + sum);
        }
    }
}
