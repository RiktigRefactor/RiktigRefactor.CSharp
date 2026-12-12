class Program
{
    static int Seven() => 7;

    static void Main()
    {
        var value = Extracted() + 0;
        if (value != 42)
        {
            throw new System.Exception("The value should be 42.");
        }
    }

    private static int Extracted() => Seven() * 6;
}
