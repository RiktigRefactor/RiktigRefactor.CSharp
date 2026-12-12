class Program
{
    static void Main()
    {
        var input = 4;
        int result = Extracted(input);
        if (result != 9)
        {
            throw new System.Exception("The result should be 9.");
        }
    }

    private static int Extracted(int input)
    {
        static int Twice(int value) => value * 2;
        var result = Twice(input) + 1;
        return result;
    }
}
