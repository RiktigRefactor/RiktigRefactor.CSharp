class Program
{
    private const bool Verbose = true;
    static string Describe(bool verbose) => verbose ? "long" : "short";

    static void Main()
    {
        if (Describe(Verbose) != "long")
        {
            throw new System.Exception("Describe(true) should be long.");
        }
    }
}
