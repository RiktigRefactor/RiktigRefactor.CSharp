class Program
{
    static int /*keep:|*/Twice(int number)
    {
#if OTHER
        System.Console.WriteLine(number);
#endif
        return number * 2;
    }

    static int /*|*/Double(int number)
    {
        return number * 2;
    }

    static void Main()
    {
        if (Double(3) + Twice(3) != 12)
        {
            throw new System.Exception("Both methods give the same.");
        }
    }
}
