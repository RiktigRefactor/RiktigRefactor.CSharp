class Program
{
    static int Sum(int a, int b) => a + b;

    static int Run(int x)
    {
        int a = x;
        int b = 1;
        return x * (a + b);
    }

    static void Main()
    {
        Check(Run(3), 12);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
