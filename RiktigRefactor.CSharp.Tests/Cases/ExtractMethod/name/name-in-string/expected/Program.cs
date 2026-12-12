class Program
{
    static int Twice(int value)
    {
        return Scale(value);
    }

    private static int Scale(int value) => value * 2;

    static void Main()
    {
        var text = "Scale";
        if (Twice(4) != 8 || text.Length != 5)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
