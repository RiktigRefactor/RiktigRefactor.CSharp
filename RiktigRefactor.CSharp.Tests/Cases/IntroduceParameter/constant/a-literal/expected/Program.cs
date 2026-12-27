class Program
{
    static decimal Total(decimal price, int count, decimal tax)
    {
        return price * count * tax;
    }

    static decimal Bill(decimal price) => Total(price, 3, 2);

    static void Main()
    {
        Check(Bill(5m), 30m);
        Check(Total(1.5m, 1, 2), 3.0m);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
