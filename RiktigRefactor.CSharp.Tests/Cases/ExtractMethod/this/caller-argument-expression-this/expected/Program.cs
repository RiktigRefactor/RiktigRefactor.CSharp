using System.Runtime.CompilerServices;

public static class Log
{
    public static string Expr(int value, [CallerArgumentExpression("value")] string text = "") => text;
}

class Counter
{
    int count = 2;

    public string Describe() => Extracted();

    private string Extracted() => Log.Expr(count);
}

class Program
{
    static void Main()
    {
        var text = new Counter().Describe();
        if (text != "count")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
