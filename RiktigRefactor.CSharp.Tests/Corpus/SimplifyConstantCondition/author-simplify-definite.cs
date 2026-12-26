// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static int A() { int x; /*@a*/if (true) { x = 1; } return x; }
    static int B() { int x; /*@b*/if (false) { } else { x = 2; } return x; }
    static int C() { /*@c*/if (true) { return 1; } else { Console.WriteLine("no"); } }
    static int D() { int x; /*@d*/if (false) { return x; } return 5; }
    static int E() { /*@e*/if (true) { return 1; } return 2; }
    static int F() { int i = 0; while (true) { /*@f*/if (true) { break; } } return i; }
    static int G() { try { /*@g*/if (true) { throw new Exception("a"); } } catch (Exception) when (1 == 1) { return 7; } }
    static void Main() { Console.WriteLine(A() + B() + C() + D() + E() + F() + G()); }
}
