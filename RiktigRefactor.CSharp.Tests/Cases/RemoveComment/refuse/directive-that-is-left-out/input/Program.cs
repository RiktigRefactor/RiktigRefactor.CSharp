using System;

class Program
{
    static void Main()
    {
        var total = 3;
#if FEATURE
#if OTHER // nested
        total++;
#endif
#endif
        if (total != 3) throw new Exception();
    }
}
