// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class S { public S(Action a) { a(); } }
static class L { public static void Deconstruct(this S s, out int p, out int q) { Console.WriteLine("called"); p = q = 1; } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        var (p, q) = new S(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); });
    }
}
