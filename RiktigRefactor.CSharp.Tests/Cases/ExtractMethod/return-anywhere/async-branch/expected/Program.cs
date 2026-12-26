using System;

class Program
{
    static async System.Threading.Tasks.Task<int> Load(int id)
    {
        await System.Threading.Tasks.Task.Yield();
        if (id < 0)
        {
            return Extracted(id);
        }

        return id;
    }

    private static int Extracted(int id)
    {
        var positive = -id;
        return positive * 2;
    }

    static void Main()
    {
        Check(Load(-3).GetAwaiter().GetResult(), 6);
        Check(Load(3).GetAwaiter().GetResult(), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
