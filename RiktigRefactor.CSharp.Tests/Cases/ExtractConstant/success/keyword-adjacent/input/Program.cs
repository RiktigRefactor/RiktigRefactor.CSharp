class Program
{
    static string Label()
    {
        return/*[*/"x"/*]*/;
    }

    static void Main()
    {
        if (Label() != "x")
        {
            throw new System.Exception("Label should give x.");
        }
    }
}
