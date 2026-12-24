// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Dyn(Func<object> f) { try { return f().ToString(); } catch (Exception e) { return e.GetType().Name; } }
    public int /*@kept*/A(int x) => x;
    public int /*@a*/B(int x) => x;
    static void Main()
    {
        Console.WriteLine((typeof(P).GetMethod("B") != null) + "" + new P().B(1));
    }
}
