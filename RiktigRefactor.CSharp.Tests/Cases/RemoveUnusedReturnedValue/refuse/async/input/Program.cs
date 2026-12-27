class Program
{
    static async System.Threading.Tasks.Task<(int, int)> Both(int number)
    {
        await System.Threading.Tasks.Task.Yield();
        return (/*|*/number, number);
    }

    static async System.Threading.Tasks.Task<int> Score()
    {
        var (first, second) = await Both(5);
        return second;
    }

    static void Main()
    {
        Check(Score().Result, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
