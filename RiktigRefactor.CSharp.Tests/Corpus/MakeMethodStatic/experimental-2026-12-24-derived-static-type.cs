// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class A { public string /*@a*/Name() => Kind(this); static string Kind(A a) => "A"; static string Kind(object a) => "o"; } class B : A { }
class P
{
    static void Main()
    {
        Console.WriteLine(new B().Name());
    }
}
