class Program
{
    static void Main()
    {
        static int Twice(int value) => value * 2;

        var result = /*[*/Twice(4) + 1/*]*/;
        if (result != 9)
        {
            throw new System.Exception("The result should be 9.");
        }
    }
}
