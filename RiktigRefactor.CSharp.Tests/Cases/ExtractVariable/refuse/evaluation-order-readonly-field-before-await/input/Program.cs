using System;
using System.Threading.Tasks;

class Job
{
    readonly TaskCompletionSource gate = new();
    readonly int number;

    public Job()
    {
        var run = RunAsync();
        number = 5;
        gate.SetResult();
        Seen = run.Result;
    }

    public int Seen { get; }

    static int First(int first, int second) => first;

    async Task<int> WaitAsync()
    {
        await gate.Task;
        return 1;
    }

    async Task<int> RunAsync()
    {
        return First(number, /*[*/await WaitAsync()/*]*/);
    }
}

class Program
{
    static void Main()
    {
        var seen = new Job().Seen;
        if (seen != 0)
        {
            throw new Exception("The field was read too late: " + seen);
        }
    }
}
