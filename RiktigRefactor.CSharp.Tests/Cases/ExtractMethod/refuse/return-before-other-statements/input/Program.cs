using System;

class Program
{
    static int calls;

    static void Count(bool skip)
    {
        /*[*/if (skip)
        {
            return;
        }/*]*/

        calls++;
    }

    static void Main()
    {
        Count(true);
        Count(false);
        if (calls != 1)
        {
            throw new Exception($"One call should be counted, not {calls}.");
        }
    }
}
