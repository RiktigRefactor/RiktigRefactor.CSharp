class Program
{
    static (string, string) Endgame(int first, int second)
    {
        var lead = first > second ? "ahead" : "behind";
        var result = "Win, " + lead;
        return (/*|*/lead, result);
    }

    static string Score()
    {
        string lead, result;
        object both = (lead, result) = Endgame(2, 1);
        return both.ToString()!;
    }

    static void Main()
    {
        Check(Score(), "(ahead, Win, ahead)");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
