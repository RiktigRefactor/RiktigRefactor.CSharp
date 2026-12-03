class Program
{
    static int Counter;

    static int Next()
    {
        Counter++;
        return Counter;
    }

    static int First(int kept, int ignored)
    {
        return kept;
    }

    static int Run()
    {
        int kept = 7;
        int ignored = Next();
        return kept;
    }

    static void Main()
    {
        Check(Run(), 7);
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
