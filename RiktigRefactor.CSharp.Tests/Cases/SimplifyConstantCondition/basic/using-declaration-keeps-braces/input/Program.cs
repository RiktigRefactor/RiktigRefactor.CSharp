using System;

class Program
{
    static void Main()
    {
        /*|*/if (true)
        {
            using var resource = new Resource();
        }

        Check(Resource.IsDisposed, true);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

class Resource : IDisposable
{
    public static bool IsDisposed { get; private set; }

    public void Dispose() => IsDisposed = true;
}
