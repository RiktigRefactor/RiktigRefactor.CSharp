// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if (true) int.TryParse("5", out var y);
        /*@b*/if (false) Console.WriteLine(1);
        else
            int.TryParse("6",
                out var y);
        { string y = "s"; Console.WriteLine(y); }
    }
}
