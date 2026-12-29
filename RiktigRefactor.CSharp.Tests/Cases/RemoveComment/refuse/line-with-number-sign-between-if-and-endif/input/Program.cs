using System;

class Program
{
    static void Main()
    {
        var total = 3;
#if !FEATURE
        /* The other way:
#else
        total += 2;
        */
        total++;
#endif
        if (total != 4) throw new Exception();
    }
}
