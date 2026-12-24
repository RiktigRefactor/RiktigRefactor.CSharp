using System;

class Program
{
    static int Twice(int number)
    {
#if NEVER_DEFINED
        var result = 0;
        return result;
#else
        return 2 * number;
#endif
    }

    static void Main()
    {
        var /*|*/result = Twice(2);
        if (result != 4)
        {
            throw new Exception("Expected 4.");
        }
    }
}
