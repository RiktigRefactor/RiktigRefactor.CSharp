using System;

class Source : IDisposable
{
    public static int Disposed;

    int value = 7;

    public int Value => value;

    public void Dispose()
    {
        value = 0;
        Disposed++;
    }
}

class Program
{
    static int Read(int extra)
    {
        using var source = new Source();
        return ((Func<int, Source, int>)(static (extra, source) =>
        {
            if (extra == 0)
            {
                return source.Value;
            }

            return source.Value + extra;
        }))(extra, source);
    }

    static void Main()
    {
        if (Read(0) != 7 || Read(2) != 9 || Source.Disposed != 2)
        {
            throw new Exception("The source should be read before it is disposed.");
        }
    }
}
