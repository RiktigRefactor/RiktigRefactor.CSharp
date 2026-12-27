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
        object lead = new System.IO.MemoryStream();
        string result;
        (lead, result) = Endgame(2, 1);
        return result;
    }

    static void Main()
    {
        Check(Score(), "Win, ahead");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
