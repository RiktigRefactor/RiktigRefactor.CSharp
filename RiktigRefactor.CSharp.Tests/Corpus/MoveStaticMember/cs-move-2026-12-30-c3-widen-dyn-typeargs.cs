// ATTACK a Q --widen-accessibility
using System; using System.Collections.Generic;
class P { public int V; static P operator_(P p) => p; void Inc() => V++; public static void /*@a*/F(P p) => p.Inc(); }
class Q { }
class M { static void T(dynamic d) { try { d.Inc(); Console.WriteLine("ok"); } catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException) { Console.WriteLine("inaccessible"); } } static void Main() { var p = new P(); T(p); P.F(p); Console.WriteLine(p.V); } }
