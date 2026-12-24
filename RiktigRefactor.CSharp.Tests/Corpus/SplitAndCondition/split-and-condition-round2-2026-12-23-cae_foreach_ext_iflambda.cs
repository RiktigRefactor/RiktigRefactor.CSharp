// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class S { public S(Action a) { a(); } }
static class L { public static IEnumerator<int> GetEnumerator(this S s, [CallerArgumentExpression("s")] string e = "") { Console.WriteLine("[" + e + "]"); yield break; } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        foreach (var x in new S(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); })) { }
    }
}
