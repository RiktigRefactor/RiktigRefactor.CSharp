class Program
{
    static int Down(int count)
    {
        if (count < 3)
        {
            return count;
        }

        return Down(count - /*[*/3/*]*/);
    }

    static void Main()
    {
        Check(Down(11), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
