// ATTACK a Q
// ATTACK b Q
using System; using System.Threading; using System.Threading.Tasks;
class P { static AsyncLocal<int> Al = new(); internal static AsyncLocal<int> L => Al; public static async Task /*@a*/F() { L.Value = 5; await Task.Yield(); Console.WriteLine(L.Value); } public static async ValueTask<int> /*@b*/G() { throw new Exception("e"); } static async Task Main() { await F(); Console.WriteLine(L.Value); var t = G(); Console.WriteLine(t.IsFaulted); } }
class Q { }
