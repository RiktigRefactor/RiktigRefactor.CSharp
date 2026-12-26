using System;

class Program
{
    static int Run(bool isOpen)
    {
        /*|*/if (isOpen)
        {
            using var counter = new Counter();
        }

        return Counter.Disposed;
    }

    static void Main()
    {
        Check(Run(true), 1);
        Check(Run(false), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

class Counter : IDisposable
{
    public static int Disposed { get; private set; }

    public void Dispose() => Disposed++;
}
