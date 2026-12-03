class Program
{
    static int Sum(int count, int /*|*/step)
    {
        if (count <= 0)
        {
            return 0;
        }
        return count + Sum(count - step, 1);
    }

    static void Main()
    {
        Check(Sum(4, 1), 10);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
