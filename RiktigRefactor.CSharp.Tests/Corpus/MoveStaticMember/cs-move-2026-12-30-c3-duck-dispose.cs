// ATTACK a Q --widen-accessibility
using System; using System.Threading.Tasks;
class P : IAsyncDisposable { ValueTask DisposeAsync() { Console.WriteLine("priv"); return default; } ValueTask IAsyncDisposable.DisposeAsync() { Console.WriteLine("iface"); return default; } public static void /*@a*/F(P p) => p.DisposeAsync(); }
class Q { }
class M { static async Task Main() { await using (new P()) { } P.F(new P()); } }
