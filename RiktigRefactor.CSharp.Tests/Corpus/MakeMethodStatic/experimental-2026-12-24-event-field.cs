// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    event Action E;
    void /*@a*/Raise() => E?.Invoke();
    static void Main()
    {
        var p = new P();
        p.E += () => Console.WriteLine("e");
        p.Raise();
    }
}
