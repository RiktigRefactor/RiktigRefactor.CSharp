// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
enum Kind { A, B }
class P
{
    static int F(int x) => (int)global::Kind.B + x;
    static void Main()
    {
        int Kind = 3;
        Console.WriteLine(/*@a*/F(1) + Kind);
    }
}
