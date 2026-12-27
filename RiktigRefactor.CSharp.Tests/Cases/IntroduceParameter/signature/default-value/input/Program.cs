class Program
{
    static double Total(double price, int count = 1)
    {
        return price * count * /*[*/-1.5/*]*/;
    }

    static void Main()
    {
        Check(Total(2), -3.0);
        Check(Total(2, 2), -6.0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
