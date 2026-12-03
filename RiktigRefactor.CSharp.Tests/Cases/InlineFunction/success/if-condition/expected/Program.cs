class Program
{
    static bool IsEven(int number) => number % 2 == 0;

    static int Run(int n)
    {
        int number = n + 1;
        if ((number % 2 == 0))
        {
            return 1;
        }

        return 0;
    }

    static void Main()
    {
        Check(Run(3), 1);
        Check(Run(4), 0);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
