// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK f Pulled
using System; using System.Collections.Generic;
class P { static int G(int n) { int r = 0; for (int i = 0; i < n; i++) { /*[a*/if (i == 2) continue; r += i;/*]a*/ if (i == 5) { /*[b*/r *= 2; break;/*]b*/ } } /*[c*/foreach (var q in new[] { 1, 2, 3 }) { if (q == 2) continue; r += q; }/*]c*/ try { /*[d*/r++; if (r > 1000) throw new Exception();/*]d*/ } finally { Console.WriteLine("f"); } switch (r) { case > 3: /*[e*/r--; Console.WriteLine(r);/*]e*/ break; default: break; } /*[f*/using (var d = new D()) { if (r > 0) return r; }/*]f*/ return -r; }
 static void Main() { Console.WriteLine(G(3)); Console.WriteLine(G(9)); } } class D : IDisposable { public void Dispose() => Console.WriteLine("disp"); }
