class Program
{
    int Twice(int size) => size * 2;

    static void Main()
    {
        Check(new Program()./*|*/Twice(4), 8);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
