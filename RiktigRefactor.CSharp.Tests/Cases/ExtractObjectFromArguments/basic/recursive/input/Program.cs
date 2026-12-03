class Program
{
    static int /*|*/Sum(int low, int high)
    {
        if (low > high)
        {
            return 0;
        }

        return low + Sum(low + 1, high);
    }

    static void Main()
    {
        Check(Sum(1, 4), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
