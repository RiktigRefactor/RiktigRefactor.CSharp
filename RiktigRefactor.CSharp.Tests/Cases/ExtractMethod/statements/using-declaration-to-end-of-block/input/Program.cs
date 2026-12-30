using System;
using System.Collections.Generic;

class Resource(List<string> log) : IDisposable
{
    public void Dispose() => log.Add("disposed");
}

class Program
{
    static int Run(List<string> log)
    {
        var total = 0;
        for (var i = 1; i < 3; i++)
        {
            using var outer = new Resource(log);
            /*[*/using var inner = new Resource(log);
            total += i;
            log.Add("body");/*]*/
        }

        log.Add("after");
        return total;
    }

    static void Main()
    {
        var log = new List<string>();
        if (Run(log) != 3)
        {
            throw new Exception("The total is wrong.");
        }

        if (string.Join(",", log) != "body,disposed,disposed,body,disposed,disposed,after")
        {
            throw new Exception("Unexpected order: " + string.Join(",", log));
        }
    }
}
