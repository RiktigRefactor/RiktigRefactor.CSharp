using System;

class Program
{
    static void Main()
    {
        var total = 3;
#if !FEATURE
        var text = @"
#else
        /* ";
        // adds one
        total += text.Length == 0 ? 0 : 1;
#endif
#if FEATURE
        */
#endif
        if (total < 3) throw new Exception();
    }
}
