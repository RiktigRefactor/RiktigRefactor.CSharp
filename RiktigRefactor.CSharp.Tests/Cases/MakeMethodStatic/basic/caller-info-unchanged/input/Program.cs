class Order
{
    int price = 2;

    public string /*|*/Report(int qty)
    {
        var line = Log.Line();
        return $"{Log.Member()} {Log.File()} {Log.Expr(qty * 2)} {line > 0} {price}";
    }
}

class Program
{
    static void Main()
    {
        var text = new Order().Report(3);
        if (text != "Report Program.cs qty * 2 True 2")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
