class Program
{
    static int Twice(int size) => size * 2;

    static void Main()
    {
        var doubled = /*|*/Twice(4);
#if OTHER
        doubled++;
#endif
        Check(doubled, 8);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
