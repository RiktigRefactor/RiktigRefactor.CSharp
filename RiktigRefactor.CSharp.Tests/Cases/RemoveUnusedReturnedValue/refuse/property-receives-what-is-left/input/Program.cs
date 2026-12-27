class Program
{
    static (string, string) Endgame(int first, int second)
    {
        var lead = first > second ? "ahead" : "behind";
        var result = "Win, " + lead;
        return (/*|*/lead, result);
    }

    static string Log = "";

    string Result { set { Log += "set"; } }

    static Program Find() { Log += "find,"; return new Program(); }

    static void Score()
    {
        (_, Find().Result) = Endgame(2, 1);
    }

    static void Main()
    {
        Score();
        Check(Log, "find,set");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
