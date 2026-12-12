using System.Runtime.CompilerServices;

public static class Log
{
    public static string Member([CallerMemberName] string name = "") => name;
}

class Order
{
    public void Run()
    {
        /*[*/var member = Log.Member();/*]*/
        if (member != "Run")
        {
            throw new System.Exception($"Got {member}.");
        }
    }
}

class Program
{
    static void Main() => new Order().Run();
}
