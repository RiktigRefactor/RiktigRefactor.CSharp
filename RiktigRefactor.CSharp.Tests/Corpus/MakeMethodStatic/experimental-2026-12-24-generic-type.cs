// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class C<T> { public string /*@a*/Name(int x) => typeof(T).Name + x; }
class P
{
    static void Main()
    {
        var c = new C<string>();
        Console.WriteLine(c.Name(1) + new C<int>().Name(2));
    }
}
