class Ops
{
    public static int /*keep:|*/One() => 1;

    public int /*|*/Uno() => 1;
}

class Program
{
    static void Main()
    {
        if (new Ops().Uno() != 1)
        {
            throw new System.Exception("wrong one");
        }
    }
}
