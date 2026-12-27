class Program
{
    static int Count;

    static int Next() => ++Count;

    static (int, int) Both(int number)
    {
        return (/*|*/Next(), number);
    }

    static int Score()
    {
        var (next, number) = Both(5);
        return number;
    }

    static void Main()
    {
        Check(Score(), 5);
        Check(Count, 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
