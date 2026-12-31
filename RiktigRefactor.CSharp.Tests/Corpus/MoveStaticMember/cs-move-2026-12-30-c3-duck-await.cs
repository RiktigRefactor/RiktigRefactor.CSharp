// ATTACK a Q --widen-accessibility
using System; using System.Threading.Tasks; using System.Runtime.CompilerServices;
class P { TaskAwaiter<int> GetAwaiter() => Task.FromResult(1).GetAwaiter(); public static int /*@a*/F(P p) => p.GetAwaiter().GetResult(); }
static class X { public static TaskAwaiter<int> GetAwaiter(this P p) => Task.FromResult(9).GetAwaiter(); }
class Q { }
class M { static async Task Main() { Console.WriteLine(await new P()); Console.WriteLine(P.F(new P())); } }
