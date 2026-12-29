using System;

class Program
{
    static void Main()
    {
        var total = 3;
#if FEATURE
        total++; // adds one
#endif
        if (total != 3) throw new Exception();
    }
}
