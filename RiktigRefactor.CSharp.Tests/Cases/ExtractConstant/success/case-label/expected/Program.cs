class Program
{
    private const int NotFound = 404;
    static string Describe(int code)
    {
        switch (code)
        {
            case NotFound:
                return "missing";
            default:
                return "other";
        }
    }

    static void Main()
    {
        if (Describe(404) != "missing" || Describe(200) != "other")
        {
            throw new System.Exception("Describe should map 404 to missing and others to other.");
        }
    }
}
