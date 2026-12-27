// ATTACK a Result
// ATTACK b GetAwaiter
using System; using System.Runtime.CompilerServices; using System.Threading.Tasks;
class W { public TaskAwaiter<int> /*@b*/Get() => Task.FromResult(1).GetAwaiter(); public int /*@a*/Res => 7; }
static class E { public static TaskAwaiter<int> GetAwaiter(this W w) => Task.FromResult(2).GetAwaiter(); }
class P { static async Task Main() { Console.WriteLine(await new W()); Console.WriteLine(new W().Res); } }
