using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class Able
{
    public TaskAwaiter<int> /*|*/GetAwaiter() => Task.FromResult(7).GetAwaiter();
}

class Program
{
    static async Task Main()
    {
        dynamic able = new Able();
        int result = await able;
        if (result != 7)
        {
            throw new Exception("Expected 7.");
        }
    }
}
