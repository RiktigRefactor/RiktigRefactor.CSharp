using System;

class Program
{
    static void Main()
    {
        var /*|*/result = 4;
#if NEVER_DEFINED
        result++;
#endif
        if (result != 4)
        {
            throw new Exception("Expected 4.");
        }
    }
}
