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
        var (lead, result) = Endgame(2, 1);
        System.Func<string> read = () => lead;
        return result + read();
    }

    static void Main()
    {
        Check(Score(), "Win, aheadahead");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
