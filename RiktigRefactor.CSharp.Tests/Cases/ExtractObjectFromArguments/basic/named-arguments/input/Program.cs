class Program
{
    static string Quote(string sku, decimal price, int qty)
    {
        return sku + "=" + price * qty;
    }

    static void Main()
    {
        Check(/*|*/Quote("a", qty: 2, price: 5m), "a=10");
        Check(Quote(sku: "b", price: 3m, qty: 3), "b=9");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
