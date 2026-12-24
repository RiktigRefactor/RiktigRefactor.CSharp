using System;

class Program
{
    static int First(int[] numbers)
    {
        foreach (var number in numbers)
        {
            /*[*/if (number > 5)
            {
                return number;
            }

            break;/*]*/
        }

        return 0;
    }

    static void Main()
    {
        if (First([7]) != 7 || First([1, 7]) != 0)
        {
            throw new Exception("The first number is wrong.");
        }
    }
}
