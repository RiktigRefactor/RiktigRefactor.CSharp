class Program
{
    static string /*|*/Show(int x, int y)
    {
        return "pair" + (x + y);
    }

    static string Show(object value)
    {
        return "object";
    }

    static void Main()
    {
        Check(Show(null!), "object");
        Check(Show(1, 2), "pair3");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
