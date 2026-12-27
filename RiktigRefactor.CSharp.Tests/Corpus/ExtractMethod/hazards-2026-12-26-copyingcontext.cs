// ATTACK a Pulled
using System; using System.Collections.Generic; using System.Threading; using System.Threading.Tasks;
class Ctx : SynchronizationContext { public Queue<(SendOrPostCallback, object)> Q; public override void Post(SendOrPostCallback d, object s) { lock (Q) Q.Enqueue((d, s)); }
 public void Run(Task t) { while (!t.IsCompleted || Q.Count > 0) { (SendOrPostCallback, object) w; lock (Q) { if (Q.Count == 0) { Monitor.Exit(Q); Thread.Sleep(1); Monitor.Enter(Q); continue; } w = Q.Dequeue(); } SetSynchronizationContext(new Ctx { Q = Q }); w.Item1(w.Item2); } } }
class P { static async Task Work(Ctx c) { int x = 0; /*[a*/await Task.Yield(); x = Step(c);/*]a*/ Console.WriteLine("after " + x); }
 static int Step(Ctx c) { c.Post(_ => Console.WriteLine("other"), null); return 1; }
 static void Main() { var old = SynchronizationContext.Current; var c = new Ctx { Q = new() }; SynchronizationContext.SetSynchronizationContext(c); c.Run(Work(c)); SynchronizationContext.SetSynchronizationContext(old); } }
