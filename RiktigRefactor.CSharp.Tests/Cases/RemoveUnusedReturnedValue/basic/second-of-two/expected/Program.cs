class Program
{
    static string Endgame(int first, int second)
    {
        var lead = first > second ? "ahead" : "behind";
        var result = "Win, " + lead;
        return lead;
    }

    static string Score(int first, int second)
    {
        var lead = Endgame(first, second);
        return lead;
    }

    static void Main()
    {
        Check(Score(2, 1), "ahead");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
