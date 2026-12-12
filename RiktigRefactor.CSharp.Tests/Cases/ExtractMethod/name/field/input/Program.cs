class Program
{
    static int count = 2;

    static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }

    static void Main()
    {
        if (Twice(4) != 8 || count != 2)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
