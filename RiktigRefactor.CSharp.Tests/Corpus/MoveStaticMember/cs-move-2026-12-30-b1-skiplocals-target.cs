// ATTACK a Q
using System;
using System.Runtime.CompilerServices;
class P
{
    public static int /*@a*/F() { Span<int> s = stackalloc int[2]; return s[1]; }
    static void Main() { Console.WriteLine(F()); }
}
[SkipLocalsInit] class Q { }
