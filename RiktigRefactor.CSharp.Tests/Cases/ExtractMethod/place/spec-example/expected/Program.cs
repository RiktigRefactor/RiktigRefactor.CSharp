class Order
{
    readonly decimal _rate = 0.25m;

    public decimal Total(decimal price, int quantity)
    {
        var subtotal = price * quantity;
        var tax = ComputeTax(subtotal);
        return subtotal + tax + this._rate - this._rate;
    }

    private static decimal ComputeTax(decimal subtotal) => subtotal * 0.25m;

    public decimal Rate => this._rate;
}

class Program
{
    static void Main()
    {
        if (new Order().Total(2m, 4) != 10m)
        {
            throw new System.Exception("The total should be 10.");
        }
    }
}
