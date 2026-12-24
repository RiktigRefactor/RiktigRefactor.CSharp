using System;

class Program
{
    static bool Halve(ref int number)
    {
        /*[*/if (number % 2 != 0)
        {
            return false;
        }

        number /= 2;
        return true;/*]*/
    }

    static void Main()
    {
        var number = 8;
        if (!Halve(ref number) || number != 4)
        {
            throw new Exception($"The number should be 4, but is {number}.");
        }
    }
}
