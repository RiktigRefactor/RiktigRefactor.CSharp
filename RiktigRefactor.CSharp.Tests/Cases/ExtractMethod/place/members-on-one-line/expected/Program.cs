class Program
{
    static int Twice(int value) => Extracted(value);

    private static int Extracted(int value) => value * 2; static int Thrice(int value) => value * 3;

    static void Main()
    {
        if (Twice(4) + Thrice(1) != 11)
        {
            throw new System.Exception("The result should be 11.");
        }
    }
}
