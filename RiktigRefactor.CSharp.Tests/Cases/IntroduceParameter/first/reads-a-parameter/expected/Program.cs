class Program
{
    static int Total(int price, int count, int tax)
    {
        return tax;
    }

    static void Main()
    {
        var cost = 7;
        Check(Total(cost, 2, 2 * cost - 1), 13);
        Check(Total(-3, 2, 2 * (-3) - 1), -7);
        Check(Total(count: 4, price: cost, tax: 4 * cost - 1), 27);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
