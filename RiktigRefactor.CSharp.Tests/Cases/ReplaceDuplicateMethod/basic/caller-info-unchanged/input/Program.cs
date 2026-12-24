public static class First
{
    public static string /*keep:|*/Describe(int x) => $"{Log.Member()} {Log.File()} {Log.Expr(x * 2)} {Log.Line() > 0}";
}

public static class Second
{
    public static string /*|*/Describe(int x) => $"{Log.Member()} {Log.File()} {Log.Expr(x * 2)} {Log.Line() > 0}";
}

class Program
{
    static void Main()
    {
        var text = Second.Describe(3);
        if (text != "Describe Program.cs x * 2 True")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
