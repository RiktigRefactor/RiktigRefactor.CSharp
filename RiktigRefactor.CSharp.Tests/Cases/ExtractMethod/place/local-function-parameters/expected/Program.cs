class Program
{
    static void Main()
    {
        int Scale(int value, int factor)
        {
            return Extracted(value, factor);
        }

        if (Scale(4, 5) != 21)
        {
            throw new System.Exception("The result should be 21.");
        }
    }

    private static int Extracted(int value, int factor) => value * factor + 1;
}
