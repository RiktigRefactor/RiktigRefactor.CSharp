class Program
{
    static void Main()
    {
        var doubled = Numbers./*|*/Twice(4);
        Check(doubled, 8);
        Check(Audit.Count, 1);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
