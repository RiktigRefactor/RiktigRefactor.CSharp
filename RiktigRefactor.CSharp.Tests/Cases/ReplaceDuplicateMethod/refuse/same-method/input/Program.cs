static class Ops
{
    public static int /*keep:|*/One() => 1;
}

class Program
{
    static void Main()
    {
        if (Ops./*|*/One() != 1)
        {
            throw new System.Exception("wrong one");
        }
    }
}
