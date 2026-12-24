partial class Program
{
    private static partial int Twice(int number);

    private static partial int Twice(int /*|*/number)
    {
        return number * 2;
    }

    static void Main()
    {
        if (Twice(3) != 6)
        {
            throw new System.Exception("Twice 3 is 6.");
        }
    }
}
