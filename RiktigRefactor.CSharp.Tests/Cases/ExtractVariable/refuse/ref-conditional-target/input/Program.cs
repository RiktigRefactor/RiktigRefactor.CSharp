using System;

class Program
{
    static void Main()
    {
        var first = 1;
        var second = 2;
        (/*[*/first > 0 ? ref first : ref second/*]*/) = 5;
        if (first != 5)
        {
            throw new Exception("Expected the first variable to be assigned.");
        }
    }
}
