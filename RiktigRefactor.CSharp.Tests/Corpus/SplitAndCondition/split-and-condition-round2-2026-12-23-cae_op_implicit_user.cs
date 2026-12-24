// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class W { public string E = ""; public static W Make(Action v, [CallerArgumentExpression("v")] string e = "") => new W { E = e }; }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        Console.WriteLine("[" + W.Make(delegate { /*@a*/if (A() && B()) Console.WriteLine("x"); }).E + "]");
    }
}
