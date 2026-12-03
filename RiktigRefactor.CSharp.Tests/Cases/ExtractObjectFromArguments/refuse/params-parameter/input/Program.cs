class Program
{
    static int /*|*/Total(int first, params int[] rest)
    {
        return first + rest.Length;
    }

    static void Main()
    {
        Check(Total(1, 2, 3), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
