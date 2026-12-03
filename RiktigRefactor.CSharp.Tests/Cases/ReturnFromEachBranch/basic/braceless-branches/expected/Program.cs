class Program
{
    static int Sign(int n)
    {
        int sign;
        if (n < 0)
            return -1;
        else if (n == 0)
            return 0;
        else
            return 1;
    }
    static void Main()
    {
        Check(Sign(-4), -1);
        Check(Sign(0), 0);
        Check(Sign(4), 1);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
