class Program
{
    static string? Suffix() => "b";

    static void Main()
    {
        string? text = null;
        /*[*/text = "a" + Suffix();/*]*/
        if (text.Length != 2)
        {
            throw new System.Exception("The text should have 2 characters.");
        }
    }
}
