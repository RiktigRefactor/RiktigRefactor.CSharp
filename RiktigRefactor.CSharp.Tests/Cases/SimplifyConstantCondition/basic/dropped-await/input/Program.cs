using System;
using System.Threading.Tasks;

class Program
{
    static async Task FailAsync()
    {
        /*|*/if (false)
        {
            await Task.Yield();
        }

        throw new InvalidOperationException();
    }

    static void Main()
    {
        Check(FailAsync().IsFaulted, true);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
