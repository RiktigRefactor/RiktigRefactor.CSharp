// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Dyn(Func<object> f) { try { return f().ToString(); } catch (Exception e) { return e.GetType().Name; } }
    static Action /*@kept*/A() { static void F() { } return F; }
    static Action /*@a*/B() { static void F() { } return F; }
    static void Main()
    {
        Console.WriteLine(A() == B());
    }
}
