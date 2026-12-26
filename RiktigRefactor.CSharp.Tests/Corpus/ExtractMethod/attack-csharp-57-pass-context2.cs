// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
class Pump : SynchronizationContext
{
    readonly Queue<(SendOrPostCallback, object?)> queue = new();
    public override void Post(SendOrPostCallback d, object? state) { lock (queue) { queue.Enqueue((d, state)); Monitor.Pulse(queue); } }
    public void Run(Func<Task> start)
    {
        var old = Current;
        SetSynchronizationContext(this);
        try
        {
            var task = start();
            while (true)
            {
                (SendOrPostCallback, object?) item;
                lock (queue)
                {
                    while (queue.Count == 0 && !task.IsCompleted) Monitor.Wait(queue, 20);
                    if (queue.Count == 0) break;
                    item = queue.Dequeue();
                }
                item.Item1(item.Item2);
            }
            task.GetAwaiter().GetResult();
        }
        finally { SetSynchronizationContext(old); }
    }
}
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static Pump pump = new();
    static string Where() => SynchronizationContext.Current is Pump ? "pump" : "free";
    static Task Slow() => Task.Run(() => Thread.Sleep(15));
    static async Task A(bool c)
    {
        /*[a*/if (c) await Slow().ConfigureAwait(false);
        L("a in " + Where());/*]a*/
        L("a after " + Where());
        await Task.Yield();
        L("a end " + Where());
    }
    static async Task B(bool c)
    {
        /*[b*/var t = c ? Slow() : Task.CompletedTask;
        await t.ConfigureAwait(false);/*]b*/
        L("b after " + Where());
    }
    static async Task C()
    {
        var scheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;
        await Task.Factory.StartNew(async () =>
        {
            /*[c*/await Slow();
            L("c in " + (TaskScheduler.Current == scheduler));/*]c*/
            L("c after " + (TaskScheduler.Current == scheduler));
        }, CancellationToken.None, TaskCreationOptions.None, scheduler).Unwrap();
    }
    static async Task D()
    {
        var tcs = new TaskCompletionSource<int>();
        var order = new List<string>();
        async Task Waiter(string name)
        {
            /*[d*/await tcs.Task;
            order.Add(name + " in");/*]d*/
            order.Add(name + " after");
        }
        var w1 = Waiter("one");
        var w2 = Waiter("two");
        tcs.SetResult(1);
        await Task.WhenAll(w1, w2);
        L(string.Join(", ", order));
    }
    static async Task E()
    {
        /*[e*/await Slow();
        L("e in " + Where());/*]e*/
        await Slow().ConfigureAwait(false);
        /*[f*/await Slow();
        L("f in " + Where());/*]f*/
        L("f after " + Where());
    }
    static async Task F()
    {
        try
        {
            /*[g*/await Slow().ConfigureAwait(false);
            throw new InvalidOperationException("g");/*]g*/
        }
        catch (InvalidOperationException) { L("g caught " + Where()); }
        finally { L("g finally " + Where()); }
    }
    static void Main()
    {
        pump.Run(() => A(true)); pump.Run(() => A(false)); pump.Run(() => B(true)); pump.Run(() => B(false)); pump.Run(C); pump.Run(D); pump.Run(E); pump.Run(F);
    }
}
