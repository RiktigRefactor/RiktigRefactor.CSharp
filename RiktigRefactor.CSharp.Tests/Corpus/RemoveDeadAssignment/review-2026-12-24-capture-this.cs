// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    Action Make() => () =>
    {
        P x;
        /*@a*/x = this;
    };
    static void Main() { Console.WriteLine(new P().Make() == new P().Make()); }
}
