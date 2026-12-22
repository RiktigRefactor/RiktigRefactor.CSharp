// ATTACK a x
// ATTACK b a
// ATTACK c i
// ATTACK d e
// ATTACK e s
using System; using System.Linq;
class P { static int /*@e*/fld = 100; static void Main() { int /*@a*/a = 10; Func<int, int> f = x => x + a; Func<int, int> g = static x => x + fld; int s = 1; Console.WriteLine(f(1) + g(1) + s);
  for (int /*@c*/k = 0; k < 2; k++) { Action h = () => { int i = 5; Console.WriteLine(i + k); }; h(); }
  try { throw new Exception("m"); } catch (Exception /*@d*/ex) when (ex.Message == "m") { Func<Exception, string> q = e => e.Message + ex.Message; Console.WriteLine(q(new Exception("n"))); }
  int L(int /*@b*/p) { int Inner(int a) => a + p; return Inner(1); } Console.WriteLine(L(2)); } }
