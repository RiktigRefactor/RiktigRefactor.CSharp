static class Ops
{
    public static int /*keep:|*/Absolute(int x) => x < 0 ? -x : x;

    public static int /*|*/Magnitude(int x)
    {
        if (x < 0)
        {
            return -x;
        }

        return x;
    }
}

class Program
{
    static void Main()
    {
        if (Ops.Magnitude(-2) != 2)
        {
            throw new System.Exception("wrong magnitude");
        }
    }
}
