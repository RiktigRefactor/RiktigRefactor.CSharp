class Program
{
    static (int, int) Both(int number)
    {
        return (/*|*/number, number + 1);
    }

    static int Score()
    {
        System.Func<int, (int, int)> both = Both;
        var (first, second) = both(5);
        return first + second;
    }

    static void Main()
    {
        Check(Score(), 11);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
