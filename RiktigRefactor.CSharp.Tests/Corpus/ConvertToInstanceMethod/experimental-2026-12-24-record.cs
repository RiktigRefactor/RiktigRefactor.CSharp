// ATTACK a q
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
record Q(int V);
class P
{
    static string /*@a*/Name(Q q) => q.V + "";
    static void Main()
    {
        Console.WriteLine(Name(new Q(1)) + new Q(1));
    }
}
