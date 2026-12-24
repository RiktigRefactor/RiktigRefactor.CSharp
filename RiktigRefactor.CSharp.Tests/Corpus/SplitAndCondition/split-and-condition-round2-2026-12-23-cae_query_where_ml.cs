// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class S { public S Where(Func<int, bool> f, [CallerArgumentExpression("f")] string e = "") { Console.WriteLine("[" + e + "]"); return this; } public int Select(Func<int, int> f, [CallerArgumentExpression("f")] string e = "") { Console.WriteLine("[" + e + "]"); return f(1); } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        /*@a*/if (A() && B())
        {
            var r = from x in new S() where x >
                0 select x +
                1;
        }
    }
}
