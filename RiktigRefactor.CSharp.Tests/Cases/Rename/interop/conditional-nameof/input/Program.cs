#define TRACING
using System;
using System.Diagnostics;

static class Flags
{
    public const bool /*|*/TRACING = true;
}

class Program
{
    static int calls;

    [Conditional(nameof(Flags.TRACING))]
    static void Log(int call) => Console.WriteLine("call " + call);

    static void Main()
    {
        Log(++calls);
        Console.WriteLine(calls);
        if (calls != 1)
            throw new Exception("Log was called " + calls + " times");
    }
}
