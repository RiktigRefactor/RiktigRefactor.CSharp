// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string F(dynamic /*@a*/x) { return G(x); }
    static string G(byte b) => "b"; static string G(object b) => "o"; static string G(int b) => "i";
    static void Main()
    {
        Console.WriteLine(F(5));
    }
}
