// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Dyn(Func<object> f) { try { return f().ToString(); } catch (Exception e) { return e.GetType().Name; } }
    static object /*@kept*/A() => new { X = 1 };
    static object /*@a*/B() => new { X = 1 };
    static void Main()
    {
        Console.WriteLine(A().Equals(B()));
    }
}
