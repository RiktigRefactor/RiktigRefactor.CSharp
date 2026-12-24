class Program
{
    static int Parse(string text)
    {
        if (/*[*/int.TryParse(text, out var number)/*]*/)
        {
            return number;
        }

        return -1;
    }

    static void Main()
    {
        if (Parse("12") != 12)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}
