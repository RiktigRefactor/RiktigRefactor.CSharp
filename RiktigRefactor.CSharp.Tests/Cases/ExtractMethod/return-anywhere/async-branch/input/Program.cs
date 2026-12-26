using System;

class Program
{
    static async System.Threading.Tasks.Task<int> Load(int id)
    {
        await System.Threading.Tasks.Task.Yield();
        if (id < 0)
        {
            /*[*/var positive = -id;
            return positive * 2;/*]*/
        }

        return id;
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
