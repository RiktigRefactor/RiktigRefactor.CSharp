using System;

class Program
{
    static void Main()
    {
        var total = 3;
#if FEATURE
        /*
#else
        // adds one
        total++;
#endif
#if FEATURE
        */
#endif
        if (total != 4) throw new Exception();
    }
}
