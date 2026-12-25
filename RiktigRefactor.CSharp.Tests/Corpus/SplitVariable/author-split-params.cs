// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
// ATTACK g second
// ATTACK h second
// ATTACK i second
// ATTACK j second
// ATTACK k second
// ATTACK l second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int A(int x) { L(x); /*@a*/x = 5; return x; }
    static int B(ref int x) { /*@b*/x = 5; return x; }
    static int C(out int x) { /*@c*/x = 5; return x; }
    static int D(params int[] x) { L(x.Length); /*@d*/x = new[] { 1 }; return x.Length; }
    static int E(int x = 3) { L(x); /*@e*/x = x * 2; return x; }
    int _v; P(int x) { L(x); /*@f*/x = 4; _v = x; }
    int Q { set { L(value); /*@g*/value = 3; _v = value; } }
    static Func<int, int> F = x => { L(x); /*@h*/x = 6; return x; };
    static Func<int, int> F2 = (int x) => { L(x); /*@i*/x = 6; return x; };
    static int G<T>(T x, T y) { L(x); /*@j*/x = y; L(x); return 1; }
    static void Main() { int r = 1; L(A(1)); L(B(ref r)); L(r); L(C(out r)); L(r); L(D(1, 2)); L(E()); var o = new P(1); L(o._v); o.Q = 9; L(o._v); L(F(1)); L(F2(1)); G("a", "b"); L(new R(3).Get()); Loc(2); void Loc(int x) { L(x); /*@k*/x = 8; L(x); } }
}
class R(int x) { public int Get() { Console.WriteLine(x); /*@l*/x = 5; return x + Again(); } int Again() => x; }
