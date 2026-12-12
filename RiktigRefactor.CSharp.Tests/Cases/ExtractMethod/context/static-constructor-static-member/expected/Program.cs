class Registry
{
    public static readonly int Answer;

    static Registry()
    {
        Answer = Twice(21);
    }

    static int Twice(int value)
    {
        return Extracted(value);
    }

    private static int Extracted(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        if (Registry.Answer != 42)
        {
            throw new System.Exception("The answer should be 42.");
        }
    }
}
