// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static Action M(int /*@a*/x) { return () => Console.Write(x); }
    static void Main() { Console.WriteLine(M(3) == M(3)); }
}
