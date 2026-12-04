using System;
using System.Threading.Tasks;

class Source : IAsyncDisposable
{
    ValueTask DisposeAsync()
    {
        Console.WriteLine("private");
        return default;
    }

    ValueTask IAsyncDisposable.DisposeAsync()
    {
        Console.WriteLine("interface");
        return default;
    }

    public static async Task /*|*/Use()
    {
        await using (new Source())
        {
        }
    }
}

static class Target
{
}

class Program
{
    static Task Main() => Source.Use();
}
