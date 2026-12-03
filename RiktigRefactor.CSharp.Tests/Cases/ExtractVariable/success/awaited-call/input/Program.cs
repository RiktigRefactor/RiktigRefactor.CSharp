using System;
using System.Threading.Tasks;

class Program
{
    static Task<int> Load() => Task.FromResult(4);

    static async Task<int> DoubleItAsync()
    {
        return /*[*/await Load()/*]*/ * 2;
    }

    static void Main()
    {
        if (DoubleItAsync().Result != 8)
        {
            throw new Exception("Expected 8.");
        }
    }
}
