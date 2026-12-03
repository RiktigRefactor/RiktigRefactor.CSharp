class Program
{
    static int Counter;

    static int Next()
    {
        Counter++;
        return Counter;
    }

    static int Square(int value)
    {
        return value * value;
    }

    static int Run()
    {
        int value = Next();
        return value * value;
    }

    static void Main()
    {
        Check(Run(), 1);
        Check(Counter, 1);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
