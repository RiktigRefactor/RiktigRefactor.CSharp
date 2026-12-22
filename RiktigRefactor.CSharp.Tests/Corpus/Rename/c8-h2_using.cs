// ATTACK a Close
// ATTACK b DisposeAsync
// ATTACK c Dispose
using System; using System.Threading.Tasks;
class R : IAsyncDisposable { public ValueTask /*@a*/DisposeAsync() { Console.WriteLine("pattern"); return default; } ValueTask IAsyncDisposable.DisposeAsync() { Console.WriteLine("iface"); return default; } }
class R2 : IAsyncDisposable { public ValueTask /*@b*/CloseAsync() { Console.WriteLine("pattern2"); return default; } ValueTask IAsyncDisposable.DisposeAsync() { Console.WriteLine("iface2"); return default; } }
ref struct R3 : IDisposable { public void /*@c*/Close() { Console.WriteLine("pattern3"); } void IDisposable.Dispose() { Console.WriteLine("iface3"); } }
class P { static async Task Main() { await using (new R()) { } await using (new R2()) { } using (new R3()) { } new R3().Close(); } }
