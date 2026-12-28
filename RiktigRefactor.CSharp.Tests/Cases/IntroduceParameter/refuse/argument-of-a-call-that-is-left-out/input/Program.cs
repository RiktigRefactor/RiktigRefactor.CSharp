class Program
{
    static int calls;

    static int Next() => ++calls;

    [System.Diagnostics.Conditional("AUDIT")]
    static void Record(int value) => calls += value;

    static void Run()
    {
        Record(/*[*/Next()/*]*/);
    }

    static void Main()
    {
        Run();
        Check(calls, 0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
