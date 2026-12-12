class Program
{
    static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }

    static void Main()
    {
        var total = Twice(4);
        if (total != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
