class Program
{
    static void Main()
    {
        int Scale(int value, int factor)
        {
            return /*[*/value * factor + 1/*]*/;
        }

        if (Scale(4, 5) != 21)
        {
            throw new System.Exception("The result should be 21.");
        }
    }
}
