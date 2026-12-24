static class Cache<T>
{
    public static int /*|*/One() => 1;
}

static class Numbers<T>
{
    public static int /*keep:|*/Single() => 1;
}

class Program
{
    static void Main()
    {
        if (Cache<int>.One() != 1)
        {
            throw new System.Exception("wrong one");
        }
    }
}
