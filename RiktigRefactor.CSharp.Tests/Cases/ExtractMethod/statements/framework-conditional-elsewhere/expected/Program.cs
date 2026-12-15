class Program
{
    static void Main()
    {
        string? name = Extracted();
        if (name != "other")
        {
            throw new System.Exception("The name should be other.");
        }
    }

    private static string Extracted()
    {
        var name = Platform.Name();
        return name;
    }
}
