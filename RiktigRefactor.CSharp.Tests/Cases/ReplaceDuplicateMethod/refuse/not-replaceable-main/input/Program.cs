static class Other
{
    public static int /*keep:|*/Twice(int number) => number * 2;

    public static int /*|*/Main(int number) => number * 2;
}

class Program
{
    static void Main()
    {
        if (Other.Main(3) + Other.Twice(3) != 12)
        {
            throw new System.Exception("Both methods give the same.");
        }
    }
}
