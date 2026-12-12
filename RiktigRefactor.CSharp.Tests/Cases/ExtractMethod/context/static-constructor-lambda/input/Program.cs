using System;
using System.Threading;

class Registry
{
    public static readonly int Answer;

    static Registry()
    {
        var result = 0;
        var worker = new Thread(() =>
        {
            try
            {
                result = /*[*/21 * int.Parse("2")/*]*/;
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
