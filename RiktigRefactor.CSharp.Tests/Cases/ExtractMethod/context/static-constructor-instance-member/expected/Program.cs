using System;
using System.Threading;

class Registry
{
    public static readonly int Answer;

    static Registry()
    {
        var registry = new Registry();
        var result = 0;
        var worker = new Thread(() =>
        {
            try
            {
                result = registry.Twice(21);
            }
            catch (TypeInitializationException)
            {
            }
        }) { IsBackground = true };
        worker.Start();
        if (!worker.Join(TimeSpan.FromSeconds(2)))
        {
            throw new Exception("The worker should not wait for the static constructor.");
        }

        Answer = result;
    }

    public int Twice(int value)
    {
        return Extracted(value);
    }

    private int Extracted(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        if (Registry.Answer != 42)
        {
            throw new Exception("The answer should be 42.");
        }
    }
}
