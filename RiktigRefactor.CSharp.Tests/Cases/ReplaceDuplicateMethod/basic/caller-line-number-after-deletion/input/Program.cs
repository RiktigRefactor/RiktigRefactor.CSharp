using System.Runtime.CompilerServices;

static class Ops
{
    public static int /*keep:|*/One() => 1;

    public static int /*|*/Uno() => 1;

    public static int Line([CallerLineNumber] int line = 0) => line;
}

class Program
{
    static void Main()
    {
        if (Ops.Uno() + Ops.Line() <= 1)
        {
            throw new System.Exception("wrong line");
        }
    }
}
