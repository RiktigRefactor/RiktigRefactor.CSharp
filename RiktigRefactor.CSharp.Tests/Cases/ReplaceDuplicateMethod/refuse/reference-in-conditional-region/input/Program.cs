static class Ops
{
    public static int /*keep:|*/One() => 1;

    public static int /*|*/Uno() => 1;
}

class Program
{
    static void Main()
    {
        var total = 0;
#if DEBUG
        total += 1;
#else
        total += Ops.Uno();
#endif
        if (total != 1)
        {
            throw new System.Exception("wrong total");
        }
    }
}
