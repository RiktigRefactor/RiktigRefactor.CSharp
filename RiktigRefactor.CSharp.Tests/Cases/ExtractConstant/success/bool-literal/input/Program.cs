class Program
{
    static string Describe(bool verbose) => verbose ? "long" : "short";

    static void Main()
    {
        if (Describe(/*[*/true/*]*/) != "long")
        {
            throw new System.Exception("Describe(true) should be long.");
        }
    }
}
