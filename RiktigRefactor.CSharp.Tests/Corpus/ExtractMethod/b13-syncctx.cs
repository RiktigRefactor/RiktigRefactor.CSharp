// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class Ctx : SynchronizationContext { public override void Post(SendOrPostCallback d, object? s) { Console.WriteLine("post"); d(s); } }
class P { static async Task M() { /*[sel*/SynchronizationContext.SetSynchronizationContext(new Ctx()); bool has = SynchronizationContext.Current is Ctx;/*]sel*/ Console.WriteLine(has); await Task.Yield(); Console.WriteLine(SynchronizationContext.Current is Ctx); }
  static void Main() { M().Wait(); Console.WriteLine(SynchronizationContext.Current is Ctx); } }
