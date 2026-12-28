class Program
{
    static int Twice(int size)
    {
#if OTHER
        size++;
#endif
        return size * 2;
    }

    static void Main()
    {
        var result = /*|*/Twice(4);
        Check(result, 8);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
