// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Dyn(Func<object> f) { try { return f().ToString(); } catch (Exception e) { return e.GetType().Name; } }
    static Action /*@kept*/A() => () => Console.Write(1);
    static Action /*@a*/B() => () => Console.Write(1);
    static void Main()
    {
        Console.WriteLine(A() == B());
    }
}
