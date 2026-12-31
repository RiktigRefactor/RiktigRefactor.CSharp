// ATTACK a Main
using System;
using System.Threading.Tasks;
class P { static async Task Main(string[] a) { await Task.Yield(); Console.WriteLine(1); } static void /*@a*/G() => Console.WriteLine(3); }
