class Program
{
    static int calls;

    static int Next() => ++calls;

    static int Twice(int value) => value + value;

    [System.Diagnostics.Conditional("AUDIT")]
    static void Record(int value) => calls += value;

    static void Main()
    {
        Record(/*|*/Twice(Next()));
        if (calls != 0)
        {
            throw new System.Exception("The conditional call is left out with its argument.");
        }
    }
}
