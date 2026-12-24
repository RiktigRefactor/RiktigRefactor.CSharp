using System;
using System.Linq.Expressions;

static class Ops
{
    public static int /*keep:|*/One() => 1;

    public static int /*|*/Uno() => 1;
}

class Program
{
    static void Main()
    {
        Expression<Func<int>> call = () => Ops.Uno();
        if (!call.ToString().Contains("Uno", StringComparison.Ordinal))
        {
            throw new Exception(call.ToString());
        }
    }
}
