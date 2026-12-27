class Program
{
    static int Run(bool isNew)
    {
        if (isNew)
            /*|*/return 1;

        return 2;
    }

    static void Main()
    {
        Check(Run(false), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
