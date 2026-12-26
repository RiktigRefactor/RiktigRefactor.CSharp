using System;

class Program
{
    static volatile bool isStopped;

    static void Main()
    {
        var thread = new System.Threading.Thread(() => isStopped = true);
        var wasStopped = /*[*/isStopped/*]*/;
        thread.Start();
        while (!isStopped)
        {
        }

        Check(wasStopped, false);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
