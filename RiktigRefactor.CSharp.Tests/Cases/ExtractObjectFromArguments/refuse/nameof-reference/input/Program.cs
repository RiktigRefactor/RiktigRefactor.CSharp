class Program
{
    static int /*|*/Twice(int x, int y)
    {
        return (x + y) * 2;
    }

    static void Main()
    {
        Check(Twice(1, 2), 6);
        Check(nameof(Twice), "Twice");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
