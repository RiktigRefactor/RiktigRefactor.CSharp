// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

abstract class B { public abstract void M(Action a, [CallerArgumentExpression("a")] string s = ""); }
class Dd : B { public override void M(Action a, string s = "") { Console.WriteLine(s); a(); } }

class P
{

    static void Main()
    {
B b = new Dd(); b.M(() => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } });
    }
}
