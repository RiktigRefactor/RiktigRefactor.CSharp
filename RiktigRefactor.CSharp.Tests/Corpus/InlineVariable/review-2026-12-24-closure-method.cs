// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static Action Make()
    {
        var /*@a*/value = 1;
        return () => Console.Write(value);
    }
    static void Main() { Console.WriteLine(Make() == Make()); }
}
