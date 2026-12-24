// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class L : IEnumerable { public void Add(int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); } public IEnumerator GetEnumerator() => throw new Exception(); }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        /*@a*/if (A() && B())
        {
            var l = new L { 1 +
                2 };
        }
    }
}
