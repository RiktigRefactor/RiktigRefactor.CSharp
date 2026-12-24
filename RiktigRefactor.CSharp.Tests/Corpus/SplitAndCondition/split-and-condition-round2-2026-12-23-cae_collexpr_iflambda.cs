// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class L : IEnumerable<Action> { public void Add(Action v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); v(); } public IEnumerator<Action> GetEnumerator() => throw new Exception(); IEnumerator IEnumerable.GetEnumerator() => throw new Exception(); }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        L l = [() => { /*@a*/if (A() && B()) Console.WriteLine("x"); }];
    }
}
