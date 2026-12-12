class Program
{
    static void Main()
    {
        decimal price = 2.5m;
        int qty = 4;
        var total = Extracted(price, qty);
        if (total != 10m)
        {
            throw new System.Exception("The total should be 10.");
        }
    }

    private static decimal Extracted(decimal price, int qty) => price * qty;
}
