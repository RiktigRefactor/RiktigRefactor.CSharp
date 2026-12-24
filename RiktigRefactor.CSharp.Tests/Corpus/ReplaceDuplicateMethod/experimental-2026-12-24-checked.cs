// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string T(Func<int> f) { try { return f().ToString(); } catch (Exception e) { return e.GetType().Name; } }
    static int /*@kept*/A(int x) => unchecked(x + 1);
    static int /*@a*/B(int x) => checked(x + 1);
    static void Main()
    {
        Console.WriteLine(T(() => B(int.MaxValue)) + A(1));
    }
}
