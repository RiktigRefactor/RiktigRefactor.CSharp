// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class A { public string /*@a*/Name() => "A"; } class B : A { public new string Name() => "B"; }
class P
{
    static void Main()
    {
        Console.WriteLine(new B().Name() + ((A)new B()).Name());
    }
}
