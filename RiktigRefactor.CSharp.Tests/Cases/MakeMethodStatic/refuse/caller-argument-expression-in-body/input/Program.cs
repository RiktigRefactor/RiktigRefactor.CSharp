class Order
{
    int price = 2;

    public string /*|*/Describe() => Log.Expr(price);
}

class Program
{
    static void Main()
    {
        var text = new Order().Describe();
        if (text != "price")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
