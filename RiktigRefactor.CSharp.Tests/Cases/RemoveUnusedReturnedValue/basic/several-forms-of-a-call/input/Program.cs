class Program
{
    static (string, string) Endgame(int first, int second)
    {
        var lead = first > second ? "ahead" : "behind";
        var result = "Win, " + lead;
        return (lead, result);
    }

    static string Score(int first, int second)
    {
        (string lead, string result) = Endgame(first, second);
        (var /*|*/other, var more) = Endgame(second, first);
        (_, var third) = Endgame(1, 1);
        var (_, fourth) = Endgame(2, 1);
        string old, last;
        (old, last) = Endgame(1, 2);
        Endgame(5, 5);
        return result + more + third + fourth + last;
    }

    static void Main()
    {
        Check(Score(2, 1), "Win, aheadWin, behindWin, behindWin, aheadWin, behind");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
