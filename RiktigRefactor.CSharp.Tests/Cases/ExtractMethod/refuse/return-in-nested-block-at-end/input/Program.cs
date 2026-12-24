using System;

class Program
{
    static int Pick(bool outer, bool inner)
    {
        if (outer)
        {
            /*[*/if (inner)
            {
                return 1;
            }

            Console.Out.Flush();/*]*/
        }

        return 3;
    }

    static void Main()
    {
        if (Pick(true, true) != 1 || Pick(true, false) != 3)
        {
            throw new Exception("The number is wrong.");
        }
    }
}
