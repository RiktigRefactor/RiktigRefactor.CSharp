using System;

class Program
{
    static void Main()
    {
        var number = 2;
        number = Extracted(number); /* six */ // seven
        if (number != 9)
        {
            throw new Exception("number " + number);
        }
    }

    private static int Extracted(int number)
    {
        number += /* one */ 1; // two
        /* three */
        // four
        number *= (/* five */ number);
        return number;
    }
}
