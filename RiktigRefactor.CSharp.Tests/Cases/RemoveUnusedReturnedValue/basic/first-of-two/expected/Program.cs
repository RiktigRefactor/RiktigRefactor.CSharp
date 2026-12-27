class Program
{
    static string Endgame(int first, int second)
    {
        var lead = first > second ? "ahead" : "behind";
        var result = "Win, " + lead;
        return result;
    }

    static string Score(int first, int second)
    {
        var result = Endgame(first, second);
        return result;
    }

    static void Main()
    {
        Check(Score(2, 1), "Win, ahead");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
