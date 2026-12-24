using System;
using System.Collections.Generic;

class Program
{
    static readonly Queue<string> pending = new(["a", "b"]);

    static bool TakeNext() => pending.TryDequeue(out _);

    static int Take()
    {
        var /*|*/waiting = pending.Count;
        if (TakeNext())
        {
            return waiting;
        }

        return -1;
    }

    static void Main()
    {
        var waiting = Take();
        if (waiting != 2)
        {
            throw new Exception("waiting " + waiting);
        }
    }
}
