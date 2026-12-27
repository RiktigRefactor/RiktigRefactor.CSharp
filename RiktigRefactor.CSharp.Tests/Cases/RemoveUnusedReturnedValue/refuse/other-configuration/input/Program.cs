class Program
{
    public static (int, int) Both(int number)
    {
        return (/*|*/number, number + 1);
    }

    static int Score()
    {
        var (first, second) = Both(5);
    #if FAST
        second += first;
    #endif
        return second;
    }

    static void Main()
    {
        Check(Score(), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
