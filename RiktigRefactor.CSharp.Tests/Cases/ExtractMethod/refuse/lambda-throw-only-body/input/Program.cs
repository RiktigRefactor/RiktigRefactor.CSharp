using System;

static class Runner
{
    public static string Run(Action action) => "Action";

    public static string Run(Func<int> function) => "Func";
}

class Program
{
    static void Main()
    {
        var message = "stop";
        var chosen = Runner.Run(() => { /*[*/throw new Exception(message);/*]*/ });
        if (chosen != "Func")
        {
            throw new Exception($"A lambda that always throws fits both, and the one that returns a value is better, but {chosen} was chosen.");
        }
    }
}
