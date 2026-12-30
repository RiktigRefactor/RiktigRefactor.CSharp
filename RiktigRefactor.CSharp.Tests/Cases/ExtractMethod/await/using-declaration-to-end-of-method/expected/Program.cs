using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Resource(List<string> log) : IDisposable, IAsyncDisposable
{
    public void Dispose() => log.Add("disposed");

    public async ValueTask DisposeAsync()
    {
        await Task.Yield();
        log.Add("disposed async");
    }
}

class Program
{
    static async Task RunAsync(List<string> log)
    {
        log.Add("before");
        await Extracted(log);
    }

    private static async Task Extracted(List<string> log)
    {
        using var resource = new Resource(log);
        await using var other = new Resource(log);
        await Task.Yield();
        log.Add("body");
    }

    static void Main()
    {
        var log = new List<string>();
        RunAsync(log).GetAwaiter().GetResult();
        log.Add("after");
        if (string.Join(",", log) != "before,body,disposed async,disposed,after")
        {
            throw new Exception("Unexpected order: " + string.Join(",", log));
        }
    }
}
