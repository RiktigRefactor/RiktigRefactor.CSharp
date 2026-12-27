class Program
{
    static decimal Total(decimal price, decimal tax)
    {
        tax += 1;
        return price * tax;
    }

    static void Main()
    {
        Check(Total(2m, 5), 12m);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
