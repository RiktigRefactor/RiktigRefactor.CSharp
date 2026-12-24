// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int count = 1;
    static int Bump() { count = 10; return 1; }
    static void Main()
    {
        count += /*[a*/Bump()/*]a*/;
        Console.WriteLine(count);
    }
}
