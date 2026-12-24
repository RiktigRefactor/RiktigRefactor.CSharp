// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class L : IEnumerable { public IEnumerator GetEnumerator() => throw new Exception(); } static class LX { public static void Add(this L l, Action v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); v(); } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        var l = new L { () => { /*@a*/if (A() && B()) Console.WriteLine("x"); } };
    }
}
