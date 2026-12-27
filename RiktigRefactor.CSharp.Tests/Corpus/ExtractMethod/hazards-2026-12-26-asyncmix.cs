// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
// ATTACK e Pulled
// ATTACK f Pulled
// ATTACK g Pulled
using System; using System.Collections.Generic; using System.Linq; using System.Threading.Tasks;
class D : IAsyncDisposable { public async ValueTask DisposeAsync() { await Task.Yield(); Console.WriteLine("ad"); } }
class P { static async IAsyncEnumerable<int> E(int n) { for (int i = 0; i < n; i++) { /*[a*/await Task.Yield(); int s = i * i;/*]a*/ yield return s; } }
 static async Task<int> R(int k) { int t = 0; /*[b*/await foreach (var x in E(k)) t += x;/*]b*/ await using (var d = new D()) { /*[c*/await Task.Delay(1); if (t > 3) return t;/*]c*/ t++; } /*[d*/{ await using var q = new D(); t += 100; }/*]d*/ return t + /*[e*/(await Task.FromResult(k) + await Task.FromResult(t))/*]e*/; }
 static async Task Main() { Console.WriteLine(await R(1)); Console.WriteLine(await R(4)); var ts = new[] { 1, 2 }.Select(async z => /*[f*/await Task.FromResult(z) + 1/*]f*/); Console.WriteLine((await Task.WhenAll(ts)).Sum()); Task<int> tt = R(0); /*[g*/Console.WriteLine(tt.Status != TaskStatus.Faulted); int u = await tt;/*]g*/ Console.WriteLine(u); } }
