class Program
{
    static int Score()
    {
        var both = (/*|*/1, 2);
        return both.Item2;
    }

    static void Main()
    {
        Check(Score(), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
