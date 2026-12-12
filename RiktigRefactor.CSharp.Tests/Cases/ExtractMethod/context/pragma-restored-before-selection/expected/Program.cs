class Program
{
    static int Twice(int value)
    {
#pragma warning disable CS0168
        int unused;
#pragma warning restore CS0168
        return Extracted(value);
    }

    private static int Extracted(int value) => value * 2;

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
