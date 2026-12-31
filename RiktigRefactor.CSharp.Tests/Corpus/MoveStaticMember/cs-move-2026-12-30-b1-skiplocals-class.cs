// ATTACK a Q
// ATTACK b Q
using System;
using System.Runtime.CompilerServices;
[SkipLocalsInit]
class P
{
    public static unsafe int /*@a*/F() { int* p = stackalloc int[4]; p[0] = 1; return p[0]; }
    static void Main() { Console.WriteLine(F() + G()); }
    public static int /*@b*/G() { Span<int> s = stackalloc int[2]; s.Clear(); return s[1]; }
}
class Q { }
