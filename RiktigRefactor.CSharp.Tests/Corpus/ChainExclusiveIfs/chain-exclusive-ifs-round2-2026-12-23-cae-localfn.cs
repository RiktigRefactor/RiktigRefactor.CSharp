// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class P
{

    static void Main()
    {

        void M(Func<int, int> a, [CallerArgumentExpression("a")] string s = "") { Console.WriteLine(s); Console.WriteLine(a(2)); }
        M(v => { /*@a*/if (v == 1) { return 10; } if (v == 2) { return 20; } return 0; });

    }
}
