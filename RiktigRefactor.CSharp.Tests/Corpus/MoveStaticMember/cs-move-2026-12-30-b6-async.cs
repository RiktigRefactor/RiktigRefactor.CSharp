// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System; using System.Collections.Generic; using System.Threading.Tasks; using System.Runtime.CompilerServices;
class P { public static async Task<int> /*@a*/F(int x) { await Task.Yield(); return x; } public static async IAsyncEnumerable<int> /*@b*/G([EnumeratorCancellation] System.Threading.CancellationToken t = default) { yield return 1; await Task.Yield(); yield return 2; } public static async void /*@c*/V() { await Task.CompletedTask; Console.WriteLine("V"); }
 static async Task Main() { Console.WriteLine(await F(3)); await foreach (var x in G()) Console.WriteLine(x); V(); } }
class Q { }
