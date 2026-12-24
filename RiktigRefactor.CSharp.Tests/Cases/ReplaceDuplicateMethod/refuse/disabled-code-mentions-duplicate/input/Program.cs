static class Ops
{
    public static int /*keep:|*/One() => 1;

    public static int /*|*/Uno() => 1;
}

class Program
{
    static void Main()
    {
#if NEVER_DEFINED
        System.Console.WriteLine(Ops.Uno());
#endif
        if (Ops.Uno() != 1)
        {
            throw new System.Exception("wrong one");
        }
    }
}
