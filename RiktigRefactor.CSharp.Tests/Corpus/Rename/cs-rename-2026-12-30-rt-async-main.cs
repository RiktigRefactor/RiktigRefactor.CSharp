// ATTACK a Main
using System;
using System.Threading.Tasks;
class P { static async Task Main() { await Task.Yield(); Console.WriteLine(1); G(); } static void /*@a*/G(int i = 0) => Console.WriteLine(3); }
