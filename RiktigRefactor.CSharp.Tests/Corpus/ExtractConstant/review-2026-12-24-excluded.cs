// ATTACK a Limit
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main() { Console.WriteLine(/*[a*/5/*]a*/); }
#if OTHER
    static int Q() => Limit;
#endif
}
