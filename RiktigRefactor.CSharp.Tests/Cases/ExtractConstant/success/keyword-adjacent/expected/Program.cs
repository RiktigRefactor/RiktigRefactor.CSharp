class Program
{
    private const string Mark = "x";
    static string Label()
    {
        return Mark;
    }

    static void Main()
    {
        if (Label() != "x")
        {
            throw new System.Exception("Label should give x.");
        }
    }
}
