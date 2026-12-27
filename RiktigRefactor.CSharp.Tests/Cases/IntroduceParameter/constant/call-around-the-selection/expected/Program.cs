class Program
{
    static int Down(int count, int tax)
    {
        if (count < 3)
        {
            return count;
        }

        return Down(count - tax, 3);
    }

    static void Main()
    {
        Check(Down(11, 3), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
