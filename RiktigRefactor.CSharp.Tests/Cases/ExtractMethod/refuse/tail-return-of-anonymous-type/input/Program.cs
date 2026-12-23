using System;

class Program
{
    static void Main()
    {
        var make = (int number) =>
        {
            /*[*/if (number < 0)
            {
                return new { Number = 0 };
            }

            return new { Number = number };/*]*/
        };
        if (make(-1).Number != 0 || make(4).Number != 4)
        {
            throw new Exception("The number is wrong.");
        }
    }
}
