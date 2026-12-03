using System;

class Program
{
    static int Calls;

    static int Bound()
    {
        Calls++;
        return 3;
    }

    static void Main()
    {
        var index = 0;
        while (index < /*[*/Bound()/*]*/)
        {
            index++;
        }

        if (Calls != 4)
        {
            throw new Exception($"Expected 4 calls but got {Calls}.");
        }
    }
}
