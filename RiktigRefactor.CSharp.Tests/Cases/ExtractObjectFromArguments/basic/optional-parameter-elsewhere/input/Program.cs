class Program
{
    static int /*|*/Offset(int x, int y, int bonus = 10)
    {
        return x + y + bonus;
    }

    static void Main()
    {
        Check(Offset(1, 2), 13);
        Check(Offset(1, 2, 0), 3);
        Check(Offset(1, 2, bonus: 5), 8);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
