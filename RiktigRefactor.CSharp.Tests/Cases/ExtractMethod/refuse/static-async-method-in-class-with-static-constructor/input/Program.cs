using System;
using System.Threading.Tasks;

class Settings
{
    static readonly int Value;

    static Settings()
    {
        Value = 41;
    }

    public static async Task<int> LoadAsync()
    {
        await Task.Yield();
        var raw = Value;
        return /*[*/raw + 1/*]*/;
    }
}

class Program
{
    static void Main()
    {
        if (Settings.LoadAsync().GetAwaiter().GetResult() != 42)
        {
            throw new Exception("The setting should be 42.");
        }
    }
}
