class Program
{
    static (int, int) Both(int number) => (number, number + 1);

    static int Score()
    {
        var (/*|*/first, second) = Both(5);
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
