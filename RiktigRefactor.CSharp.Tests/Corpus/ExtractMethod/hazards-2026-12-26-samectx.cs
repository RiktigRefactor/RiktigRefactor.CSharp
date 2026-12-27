// ATTACK a Pulled
using System; using System.Collections.Generic; using System.Threading; using System.Threading.Tasks;
class Ctx : SynchronizationContext { public Queue<(SendOrPostCallback, object)> Q; public override void Post(SendOrPostCallback d, object s) => Q.Enqueue((d, s));
 public void Run() { while (Q.Count > 0) { var w = Q.Dequeue(); SetSynchronizationContext(this); w.Item1(w.Item2); } } }
class P { static async Task Work() { int x = 0; /*[a*/await Task.Yield(); x = 1;/*]a*/ Console.WriteLine("after " + x); }
 static void Main() { var old = SynchronizationContext.Current; var c = new Ctx { Q = new() }; SynchronizationContext.SetSynchronizationContext(c); _ = Work(); c.Post(_ => Console.WriteLine("other"), null); c.Run(); SynchronizationContext.SetSynchronizationContext(old); } }
