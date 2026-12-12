class Program
{
    static void Main()
    {
        string text = "";
        text = Extracted(text);
        if (text != "a\nb" && text != "a\r\nb")
        {
            throw new System.Exception("The verbatim string should be unchanged.");
        }
    }

    private static string Extracted(string text)
    {
        text = @"a
b";
        return text;
    }
}
