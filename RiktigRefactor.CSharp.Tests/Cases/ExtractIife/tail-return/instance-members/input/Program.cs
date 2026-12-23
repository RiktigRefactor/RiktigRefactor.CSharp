using System;

class Program
{
    int count;

    int Next()
    {
        /*[*/if (count == 2)
        {
            return count;
        }

        count++;
        return count;/*]*/
    }

    static void Main()
    {
        var program = new Program();
        if (program.Next() != 1 || program.Next() != 2 || program.Next() != 2)
        {
            throw new Exception("The counter should stop at 2.");
        }
    }
}
