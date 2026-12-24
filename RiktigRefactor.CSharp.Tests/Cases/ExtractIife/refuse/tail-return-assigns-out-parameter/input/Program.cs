using System;

class Program
{
    static bool TryHalve(int number, out int half)
    {
        /*[*/if (number % 2 != 0)
        {
            half = 0;
            return false;
        }

        half = number / 2;
        return true;/*]*/
    }

    static void Main()
    {
        if (!TryHalve(8, out var half) || half != 4)
        {
            throw new Exception("Half of 8 is 4.");
        }
    }
}
