class Program
{
    static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }

    static void Main()
    {
        var text = "Scale";
        if (Twice(4) != 8 || text.Length != 5)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
