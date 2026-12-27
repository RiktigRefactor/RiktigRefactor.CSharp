class Program
{
    static (string, string) Endgame(int first, int second)
    {
        var lead = first > second ? "ahead" : "behind";
        var result = "Win, " + lead;
        return (/*|*/lead, result);
    }

    static int Reads;

    static void Score()
    {
        var (lead, _) = Endgame(1, 2);
        (_, _) = Endgame(1, 2);
        Reads++;
    }

    static void Main()
    {
        Score();
        Check(Reads, 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
