using System;

ref struct Source : IDisposable
{
    void Dispose() => Console.WriteLine("private");

    void IDisposable.Dispose() => Console.WriteLine("interface");

    public static void /*|*/Use()
    {
        using (new Source())
        {
        }
    }
}

static class Target
{
}

class Program
{
    static void Main() => Source.Use();
}
