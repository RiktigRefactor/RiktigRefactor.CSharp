static class Ops
{
    public static string /*keep:|*/Twice(int x) => Log.Expr(x * 2);

    public static string /*|*/Double(int y) => Log.Expr(y * 2);
}

class Program
{
    static void Main()
    {
        var inner = Ops.Double(3);
        var outer = Log.Expr(Ops.Double(3).Length);
        if (!inner.EndsWith(" * 2", System.StringComparison.Ordinal) || !outer.StartsWith("Ops.", System.StringComparison.Ordinal))
        {
            throw new System.Exception($"Got {inner}, {outer}.");
        }
    }
}
