static class Ops
{
    public static int /*keep:|*/One() => 1;

    public static int /*|*/Uno()
    {
#if DEBUG
        return 1;
#else
        return 1;
#endif
    }
}

class Program
{
    static void Main()
    {
        if (Ops.Uno() != 1)
        {
            throw new System.Exception("wrong one");
        }
    }
}
