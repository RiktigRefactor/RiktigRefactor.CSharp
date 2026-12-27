class Program
{
    static (int, int) Both(int number)
    {
        if (number < 0)
        {
            return default;
        }

        return (/*|*/number, number);
    }

    static int Score()
    {
        var (first, second) = Both(5);
        return second;
    }

    static void Main()
    {
        Check(Score(), 5);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
