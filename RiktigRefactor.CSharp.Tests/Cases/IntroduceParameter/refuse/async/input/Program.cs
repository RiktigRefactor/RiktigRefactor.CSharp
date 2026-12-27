class Program
{
    static int Read() => throw new System.InvalidOperationException();

    static async System.Threading.Tasks.Task<int> Load()
    {
        var rate = /*[*/Read()/*]*/;
        await System.Threading.Tasks.Task.Yield();
        return rate;
    }

    static void Main()
    {
        var task = Load();
        Check(task.ContinueWith(done => done.IsFaulted).Result, true);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
