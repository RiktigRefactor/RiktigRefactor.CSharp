// ATTACK a x
// ATTACK b F
// ATTACK c args
using System; using System.Threading.Tasks;
class P { static int x = 5; static async Task<int> /*@b*/G(int q) { await Task.Yield(); return q; } static int F(long q) => -1; static int F(object q) => -2; static async Task Main(string[] args) { int /*@a*/loc = 2; { Console.WriteLine(loc + P.x); } Console.WriteLine(await G(3)); int /*@c*/a2 = 1; Console.WriteLine(a2 + args.Length); Console.WriteLine(F(1)); } }
