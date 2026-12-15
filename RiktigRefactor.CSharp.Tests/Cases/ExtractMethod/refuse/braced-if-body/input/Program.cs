using System;

class Program
{
    static void Main()
    {
        var total = 0;
        if (total == 0)
            /*[*/{
                total++;
            }/*]*/

        if (total != 1)
        {
            throw new Exception($"The body should run once, but total is {total}.");
        }
    }
}
