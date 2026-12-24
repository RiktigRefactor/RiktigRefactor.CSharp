// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
ref struct S { public S(Action a) { a(); } public void Dispose() { Console.WriteLine("called"); } }

class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        using (new S(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); })) { }
    }
}
