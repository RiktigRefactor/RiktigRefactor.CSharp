// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK f Pulled
// ATTACK g Pulled
using System; using System.Collections.Generic; using System.Linq;
struct Cn { public int N; public int Up() => ++N; public readonly int Get() => N; }
class P { static void Main() {
 Cn c = new Cn(); Func<int> up = () => c.Up(); up(); Console.WriteLine(/*[a*/c.N + 1/*]a*/); 
 int k = 3; Func<int> rd = () => k; Console.WriteLine(/*[b*/k + rd() * 2/*]b*/);
 var fs = new List<Func<int>>(); foreach (var i in new[] { 1, 2 }) { /*[c*/int s = i * 2; int t = s + 1;/*]c*/ fs.Add(() => s + t + i); } Console.WriteLine(fs.Sum(f => f()));
 (int A, int B) tp = (1, 2); Action mut = () => tp.A++; mut(); Console.WriteLine(/*[d*/tp.A + tp.B/*]d*/);
 int[] arr = { 1 }; Action ma = () => arr[0]++; ma(); Console.WriteLine(/*[e*/arr[0] + 1/*]e*/);
 int late; Func<int> g = null; late = 4; g = () => late; Console.WriteLine(/*[f*/late * 2/*]f*/); Console.WriteLine(g());
 Loc(5); void Loc(int p) { Func<int> h = () => p; Console.WriteLine(/*[g*/p + h()/*]g*/); p++; }
} }
