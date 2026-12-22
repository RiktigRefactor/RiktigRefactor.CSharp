// ATTACK a Fetch
// ATTACK b GetAwaiter
using System; using System.Threading.Tasks; using System.Runtime.CompilerServices;
class A1 { public TaskAwaiter<int> /*@a*/GetAwaiter() => Task.FromResult(1).GetAwaiter(); }
class A2 { public TaskAwaiter<int> /*@b*/Fetch() => Task.FromResult(3).GetAwaiter(); }
static class X { public static TaskAwaiter<int> GetAwaiter(this A1 a) => Task.FromResult(2).GetAwaiter(); public static TaskAwaiter<int> GetAwaiter(this A2 a) => Task.FromResult(4).GetAwaiter(); }
class P { static async Task Main() { Console.WriteLine(await new A1() + await new A2()); new A2().Fetch(); } }
