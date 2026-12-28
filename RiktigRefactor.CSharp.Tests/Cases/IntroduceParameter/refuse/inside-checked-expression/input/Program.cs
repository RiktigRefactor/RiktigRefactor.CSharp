class Program
{
    static int Twice(int number)
    {
        return unchecked(/*[*/number * 2/*]*/);
    }

    static void Main()
    {
        Check(Twice(int.MaxValue), -2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
