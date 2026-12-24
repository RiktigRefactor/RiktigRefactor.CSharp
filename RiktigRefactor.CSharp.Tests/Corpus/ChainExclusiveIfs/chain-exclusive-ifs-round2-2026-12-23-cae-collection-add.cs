// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;

class L : System.Collections.IEnumerable { public void Add(Action a, [CallerArgumentExpression("a")] string s = "") { Console.WriteLine(s); a(); } public System.Collections.IEnumerator GetEnumerator() => throw new Exception(); }

class P
{

    static void Main()
    {

        var l = new L { () => { var v = 1; /*@a*/if (v == 1) { Console.WriteLine("one"); } if (v == 2) { Console.WriteLine("two"); } } };

    }
}
