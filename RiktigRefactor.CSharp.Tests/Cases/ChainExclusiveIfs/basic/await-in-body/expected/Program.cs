using System;
using System.Threading.Tasks;

class Program
{
    static async Task<string> Run(int points)
    {
        var result = "";
        if (points == 0)
        {
            await Task.Yield();
            result += "A";
        }
        else if (points == 1)
        {
            result += "B";
        }

        return result;
    }

    static async Task Main()
    {
        Check(await Run(0) + await Run(1), "AB");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
