using System;

class Program
{
    static int NextMultiple(int number, int factor)
    {
        /*[*/while (true)
        {
            if (number % factor == 0)
            {
                return number;
            }

            number++;
        }/*]*/
    }

    static void Main()
    {
        if (NextMultiple(10, 7) != 14)
        {
            throw new Exception("The next multiple of 7 is 14.");
        }
    }
}
