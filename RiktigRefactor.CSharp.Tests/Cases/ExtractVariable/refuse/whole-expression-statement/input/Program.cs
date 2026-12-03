using System;

class Program
{
    static int Calls;

    static int Compute()
    {
        Calls++;
        return 1;
    }

    static void Main()
    {
        /*[*/Compute()/*]*/;
        if (Calls != 1)
        {
            throw new Exception("Expected one call.");
        }
    }
}
