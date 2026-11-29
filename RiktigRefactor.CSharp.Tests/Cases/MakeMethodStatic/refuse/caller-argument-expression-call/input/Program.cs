class Order
{
    int price = 2;

    public int /*|*/Total(int qty) => price * qty;
}

class Program
{
    static void Main()
    {
        var order = new Order();
        var text = Log.Expr(order.Total(3));
        if (text != "order.Total(3)")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
