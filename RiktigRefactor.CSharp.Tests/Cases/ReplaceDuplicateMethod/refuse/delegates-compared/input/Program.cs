using System;

static class Ops
{
    public static int /*keep:|*/One() => 1;

    public static int /*|*/Uno() => 1;
}

class Program
{
    static void Main()
    {
        Func<int> one = Ops.One;
        Func<int> uno = Ops.Uno;
        if (one == uno)
        {
            throw new Exception("the delegates are equal");
        }
    }
}
