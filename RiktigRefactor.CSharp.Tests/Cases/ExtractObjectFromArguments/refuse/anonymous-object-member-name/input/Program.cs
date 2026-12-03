class Program
{
    static string /*|*/Describe(int x, int y)
    {
        var pair = new { x, y };
        return pair.x + "," + pair.y;
    }

    static void Main()
    {
        Check(Describe(1, 2), "1,2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
