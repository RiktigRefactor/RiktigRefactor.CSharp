// ATTACK a Cleanup
// ATTACK b DisposeAsync
using System.Threading.Tasks;
class E { int i; public int Current => i; public ValueTask<bool> MoveNextAsync() => new(++i < 3); public ValueTask /*@a*/DisposeAsync() { System.Console.WriteLine("disposed"); return default; } }
class E2 { int i; public int Current => i; public ValueTask<bool> MoveNextAsync() => new(++i < 3); public ValueTask /*@b*/CloseAsync() { System.Console.WriteLine("closed"); return default; } }
class C { public E GetAsyncEnumerator() => new E(); }
class C2 { public E2 GetAsyncEnumerator() => new E2(); }
class P { static async Task Main() { await foreach (var x in new C()) System.Console.WriteLine(x); await foreach (var x in new C2()) System.Console.WriteLine(x); } }
