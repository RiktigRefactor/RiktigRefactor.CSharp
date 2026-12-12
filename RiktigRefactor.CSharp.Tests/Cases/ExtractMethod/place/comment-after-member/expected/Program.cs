class Program
{
    static int Twice(int value) => Extracted(value); // doubles

    private static int Extracted(int value) => value * 2;

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
