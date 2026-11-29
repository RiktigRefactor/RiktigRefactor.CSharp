using System.Runtime.CompilerServices;

static class Ops
{
    public static int One() => 1;

    public static int Line([CallerLineNumber] int line = 0) => line;
}

class Program
{
    static void Main()
    {
        if (Ops.One() + Ops.Line() <= 1)
        {
            throw new System.Exception("wrong line");
        }
    }
}
