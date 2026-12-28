class Program
{
    static int Count(int[] numbers)
    {
        return numbers./*[*/Length/*]*/;
    }

    static void Main()
    {
        if (Count(new[] { 1, 2, 3 }) != 3)
        {
            throw new System.Exception("There are 3 numbers.");
        }
    }
}
