// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string M<T>(int /*@a*/x, T y) { return "g" + x; }
    static string M(object y) { return "o"; }
    static void Main() { Console.WriteLine(M(3, 4)); Console.WriteLine(M(4)); }
}
