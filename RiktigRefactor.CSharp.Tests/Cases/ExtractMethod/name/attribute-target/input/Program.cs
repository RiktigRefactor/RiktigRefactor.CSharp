class Program
{
    [method: System.Obsolete("The attribute target is no name.", false)]
    static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
