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

    class Leaving : System.Runtime.CompilerServices.INotifyCompletion
    {
        public Leaving GetAwaiter() => this;

        public bool IsCompleted => false;

        public void OnCompleted(Action next) => ThreadPool.QueueUserWorkItem(_ => next());

        public void GetResult()
        {
        }
    }

    static async Task<string> Work()
    {
        /*[*/await new Leaving();/*]*/
        return Place();
    }

    static void Main()
    {
        Check(InContext(Work), "anywhere");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
