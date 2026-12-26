// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    class Pump : SynchronizationContext
    {
        public readonly Queue<(SendOrPostCallback, object?)> Queue = new();
        public int Posts;
        public bool Install = true;
        public override void Post(SendOrPostCallback d, object? state) { lock (Queue) { Posts++; Queue.Enqueue((d, state)); Monitor.Pulse(Queue); } }
        public void Run(Func<Task> start)
        {
            var old = Current;
            SetSynchronizationContext(this);
            var task = start();
            if (!Install) SetSynchronizationContext(old);
            while (!task.IsCompleted || Queue.Count > 0)
            {
                (SendOrPostCallback, object?) item;
                lock (Queue)
                {
                    while (Queue.Count == 0 && !task.IsCompleted) Monitor.Wait(Queue, 20);
                    if (Queue.Count == 0) break;
                    item = Queue.Dequeue();
                }
                item.Item1(item.Item2);
            }
            SetSynchronizationContext(old);
            task.GetAwaiter().GetResult();
        }
    }
    static Pump pump = new();
    static string Where() => SynchronizationContext.Current is Pump ? "pump" : Thread.CurrentThread.IsThreadPoolThread ? "pool" : "other";
    static Task Slow() => Task.Run(() => Thread.Sleep(15));
    static async Task A()
    {
        /*[a*/await Slow();
        L("a in " + Where());/*]a*/
        L("a after " + Where());
    }
    static async Task B()
    {
        /*[b*/await Slow().ConfigureAwait(false);
        L("b in " + Where());/*]b*/
        L("b after " + Where());
    }
    static async Task C()
    {
        /*[c*/await Task.CompletedTask.ConfigureAwait(false);
        L("c in " + Where());/*]c*/
        L("c after " + Where());
    }
    static async Task D()
    {
        pump.Post(_ => L("d queued work"), null);
        /*[d*/await Task.Yield();
        L("d in");/*]d*/
        L("d after");
        pump.Post(_ => L("d queued later"), null);
        /*[e*/await Slow();
        await Task.Yield();
        L("e in");/*]e*/
        L("e after");
    }
    static async Task F()
    {
        /*[f*/await Slow();
        await Slow();
        L("f in " + Where());/*]f*/
        L("f after " + Where() + " " + (Thread.CurrentThread.ManagedThreadId == mainThread));
    }
    static async Task G()
    {
        var v = /*[g*/await Task.Run(() => 5)/*]g*/ + 1;
        L("g " + v + " " + Where());
        var w = (/*[h*/await Task.Run(() => "s").ConfigureAwait(false)/*]h*/).Length;
        L("h " + w + " " + Where());
    }
    static int mainThread;
    static void Main()
    {
        mainThread = Thread.CurrentThread.ManagedThreadId;
        pump.Run(A); pump.Run(B); pump.Run(C); pump.Run(D); pump.Run(G);
        L("posts " + (pump.Posts > 0));
        pump = new Pump { Install = false };
        pump.Run(F);
    }
}
