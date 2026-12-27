class Program
{
    static decimal Total(decimal price, int count)
    {
        return price * count * /*[*/2/*]*/;
    }

    static decimal Bill(decimal price) => Total(price, 3);

    static void Main()
    {
        Check(Bill(5m), 30m);
        Check(Total(1.5m, 1), 3.0m);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
