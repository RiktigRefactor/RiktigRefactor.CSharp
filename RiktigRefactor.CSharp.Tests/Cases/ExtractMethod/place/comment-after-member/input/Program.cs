class Program
{
    static int Twice(int value) => /*[*/value * 2/*]*/; // doubles

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
