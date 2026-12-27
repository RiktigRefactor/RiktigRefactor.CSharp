class Program
{
    static int Count;

    static bool Next() => ++Count > 0;

    static int Run()
    {
        /*|*/return Count;
    }

    static void Main()
    {
        Check(Run(), 0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
