class Program
{
    static void Main()
    {
        int result;
        int input = 6;
        result = Extracted(input);
        if (result != 42)
        {
            throw new System.Exception($"Expected 42 but got {result}.");
        }
    }

    private static int Extracted(int input)
    {
        int result;
        result = input * 7;
        return result;
    }
}
