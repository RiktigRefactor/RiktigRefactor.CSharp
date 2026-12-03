using System;

class Program
{
    static int Calls;

    static bool Check()
    {
        Calls++;
        return true;
    }

    static void Main()
    {
        var first = true;
        if (first)
        {
        }
        else if (/*[*/Check()/*]*/)
        {
        }

        if (Calls != 0)
        {
            throw new Exception("Expected Check not to run.");
        }
    }
}
