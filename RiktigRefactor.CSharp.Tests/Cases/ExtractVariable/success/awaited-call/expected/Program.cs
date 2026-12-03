using System;
using System.Threading.Tasks;

class Program
{
    static Task<int> Load() => Task.FromResult(4);

    static async Task<int> DoubleItAsync()
    {
        var loaded = await Load();
        return loaded * 2;
    }

    static void Main()
    {
        if (DoubleItAsync().Result != 8)
        {
            throw new Exception("Expected 8.");
        }
    }
}
