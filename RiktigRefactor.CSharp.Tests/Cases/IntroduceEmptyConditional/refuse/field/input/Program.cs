class Program
{
    static bool IsNew;

    static int Run()
    {
        /*|*/return 1;
    }

    static void Main()
    {
        Check(Run(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
