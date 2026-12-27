// ATTACK a Pulled
using System; using System.Collections.Generic; using System.Threading; using System.Threading.Tasks;
class Sch : TaskScheduler { public Queue<Task> Q = new(); protected override IEnumerable<Task> GetScheduledTasks() => Q; protected override void QueueTask(Task t) => Q.Enqueue(t); protected override bool TryExecuteTaskInline(Task t, bool q) => false; public void Run() { while (Q.Count > 0) TryExecuteTask(Q.Dequeue()); } }
class P { static async Task Work() { int x = 0; /*[a*/await Task.Yield(); x = 1;/*]a*/ Console.WriteLine("after " + x); }
 static void Main() { var s = new Sch(); Task.Factory.StartNew(Work, default, TaskCreationOptions.None, s); Task.Factory.StartNew(() => Console.WriteLine("one"), default, TaskCreationOptions.None, s); s.Run(); } }
