class Program
{
    static int Run(bool flag)
    {
        return Choose(flag);

        static int Choose(bool flag)
        {
            var result = 10;
            if (flag)
            {
                return result + 1;
            }
            else
            {
                return result - 1;
            }
        }
    }
    static void Main()
    {
        Check(Run(true), 11);
        Check(Run(false), 9);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
