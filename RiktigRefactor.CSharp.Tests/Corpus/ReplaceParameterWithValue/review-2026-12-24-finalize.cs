// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    void Finalize(int /*@a*/x) { Console.WriteLine("f" + x); }
    static void Main() { new P().Finalize(3); }
}
