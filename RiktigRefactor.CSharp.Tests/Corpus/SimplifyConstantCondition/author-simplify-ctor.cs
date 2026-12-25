// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    int _a; readonly int _b;
    P() { /*@a*/if (true) { _a = 1; _b = 2; } else { _b = 3; } }
    struct Z { public int A, B; public Z(int q) { /*@b*/if (true) { A = q; } } }
    static readonly int S;
    static P() { /*@c*/if (true) { S = 5; } }
    static void Main() { var p = new P(); Console.WriteLine(p._a + p._b + S + new Z(3).A + new Z(3).B); }
}
