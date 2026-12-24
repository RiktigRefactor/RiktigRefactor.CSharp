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
        var doubled = Twice(2);
        if (doubled != 4)
        {
            throw new Exception("Expected 4.");
        }
    }
}
