// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK q -
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
class P {
    static int A() { /*[a*/throw new Exception("a");/*]a*/ }
    static int B(bool c) { int x; if (c) x = 1; else { /*[b*/Console.WriteLine("b"); throw new Exception("b");/*]b*/ } return x; }
    static int C2(int v) { switch (v) { case 1: /*[c*/throw new Exception("c");/*]c*/ case 2: return 2; } return 0; }
    static int D() { try { return 1; } catch (Exception) { /*[d*/throw;/*]d*/ } }
    static int E(bool c) { try { throw new Exception("e"); } catch (Exception) { /*[e*/if (c) throw;/*]e*/ return 5; } }
    static int F() { /*[f*/while (true) { }/*]f*/ }
    static int G() { /*[g*/Environment.Exit(3);/*]g*/ return 1; }
    static int H(bool c) { int x; /*[h*/if (c) x = 1; else throw new Exception("h");/*]h*/ return x; }
    static int I(bool c) { int x; /*[i*/if (c) { x = 1; } else { x = 2; }/*]i*/ return x; }
    static int J(bool c) { int x; /*[j*/x = 1;/*]j*/ return x; }
    static int K(bool c) { int x, y; /*[k*/x = 1; y = x + 1;/*]k*/ return x + y; }
    static int L(bool c) { int x = 0, y; /*[l*/y = x + 1; x++;/*]l*/ return x + y; }
    static int M(bool c) { int x; /*[m*/int.TryParse("5", out x);/*]m*/ return x; }
    static int N(bool c) { /*[n*/int x = 5;/*]n*/ return x; }
    static int O(bool c) { /*[o*/var (x, y) = (1, 2);/*]o*/ return x + y; }
    static int Q(object o) { if (/*[q*/o is int k/*]q*/) return k; return -1; }
    static int R(object o) { if (/*[r*/int.TryParse("5", out var k)/*]r*/) return k; return -1; }
    static int S(object o) { /*[s*/if (o is not int k) return -1;/*]s*/ return k; }
    static int T(object o) { /*[t*/const int K = 5; int z = K;/*]t*/ return K + z; }
    static int U(object o) { int a; /*[u*/_ = o is int ? (a = 1) : (a = 2);/*]u*/ return a; }
    static int V(bool c) { int x; /*[v*/if (c) x = 1;/*]v*/ if (c) x = 3; else x = 4; return x; }
    static int W(bool c) { int x; /*[w*/x = 1; if (c) throw new Exception("w");/*]w*/ return x; }
    static void Main() {
        try { A(); } catch (Exception e) { Console.WriteLine(e.Message); }
        try { B(false); } catch (Exception e) { Console.WriteLine(e.Message); }
        try { C2(1); } catch (Exception e) { Console.WriteLine(e.Message); }
        Console.WriteLine(D());
        try { E(true); } catch (Exception e) { Console.WriteLine(e.Message); }
        Console.WriteLine(E(false));
        Console.WriteLine(H(true) + I(true) + J(true) + K(true) + L(true) + M(true) + N(true) + O(true) + Q(4) + R(4) + S(4) + T(4) + U(4) + V(true) + W(false));
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
