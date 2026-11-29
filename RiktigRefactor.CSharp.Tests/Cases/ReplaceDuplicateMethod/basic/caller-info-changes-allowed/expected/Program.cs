static class Ops
{
    public static string Twice(int x) => Log.Expr(x * 2);
}

class Program
{
    static void Main()
    {
        var inner = Ops.Twice(3);
        var outer = Log.Expr(Ops.Twice(3).Length);
        if (!inner.EndsWith(" * 2", System.StringComparison.Ordinal) || !outer.StartsWith("Ops.", System.StringComparison.Ordinal))
        {
            throw new System.Exception($"Got {inner}, {outer}.");
        }
    }
}
