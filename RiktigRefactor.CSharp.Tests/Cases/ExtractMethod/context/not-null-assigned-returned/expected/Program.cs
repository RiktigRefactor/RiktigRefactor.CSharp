class Program
{
    static string? Suffix() => "b";

    static void Main()
    {
        string? text = null;
        text = Extracted(text);
        if (text.Length != 2)
        {
            throw new System.Exception("The text should have 2 characters.");
        }
    }

    private static string Extracted(string? text)
    {
        text = "a" + Suffix();
        return text;
    }
}
