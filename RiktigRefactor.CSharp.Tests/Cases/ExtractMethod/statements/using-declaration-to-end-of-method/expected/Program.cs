using System;
using System.Collections.Generic;

class Resource(List<string> log) : IDisposable
{
    public void Dispose() => log.Add("disposed");
}

class Program
{
    static void Run(List<string> log)
    {
        log.Add("before");
        Extracted(log);
    }

    private static void Extracted(List<string> log)
    {
        using var resource = new Resource(log);
        log.Add("body");
    }

    static void Main()
    {
        var log = new List<string>();
        Run(log);
        log.Add("after");
        if (string.Join(",", log) != "before,body,disposed,after")
        {
            throw new Exception("Unexpected order: " + string.Join(",", log));
        }
    }
}
