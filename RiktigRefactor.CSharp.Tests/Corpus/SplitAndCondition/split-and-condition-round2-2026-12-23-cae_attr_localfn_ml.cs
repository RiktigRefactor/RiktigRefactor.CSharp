// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
[AttributeUsage(AttributeTargets.All)] class MyAttribute : Attribute { public string E; public MyAttribute(int v, [CallerArgumentExpression("v")] string e = "") { E = e; } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        /*@a*/if (A() && B())
        {
            [My(1 +
                2)] void F() { }
            foreach (MyAttribute m in ((Action)F).Method.GetCustomAttributes(typeof(MyAttribute), false)) Show(m.E);
        }
    }
}
