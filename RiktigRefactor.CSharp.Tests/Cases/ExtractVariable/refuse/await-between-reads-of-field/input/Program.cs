using System;

class Program
{
    static readonly System.Threading.Tasks.TaskCompletionSource Started = new System.Threading.Tasks.TaskCompletionSource();

    int size = 1;

    async System.Threading.Tasks.Task Run()
    {
        var before = /*[*/this.size/*]*/;
        await Started.Task;
        Check(this.size, 2);
    }

    static void Main()
    {
        var program = new Program();
        var task = program.Run();
        program.size = 2;
        Started.SetResult();
        task.GetAwaiter().GetResult();
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
