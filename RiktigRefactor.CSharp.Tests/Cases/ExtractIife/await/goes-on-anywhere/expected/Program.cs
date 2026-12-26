using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    class Context : SynchronizationContext
    {
        public override void Post(SendOrPostCallback callback, object state)
            => ThreadPool.QueueUserWorkItem(_ =>
            {
                SetSynchronizationContext(this);
                callback(state);
                SetSynchronizationContext(null);
            });
    }

    static string Place() => Current is Context ? "context" : "anywhere";

    static SynchronizationContext Current => SynchronizationContext.Current;

    static string InContext(Func<Task<string>> run)
    {
        SynchronizationContext.SetSynchronizationContext(new Context());
        var task = run();
        SynchronizationContext.SetSynchronizationContext(null);
        return task.GetAwaiter().GetResult();
    }

    static async Task<string> Work()
    {
        string? place = await ((Func<Task<string>>)(static async () =>
        {
            await Task.Delay(20).ConfigureAwait(false);
            var place = Place();
            return place;
        }))().ConfigureAwait(false);
        return place + " " + Place();
    }

    static void Main()
    {
        Check(InContext(Work), "anywhere anywhere");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
