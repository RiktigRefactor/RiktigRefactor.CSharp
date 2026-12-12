class Program
{
    static void Main()
    {
        var price = 3;
        var text = Log.Expr(Extracted(price));
        if (text != "price * 2" && text != "Extracted(price)")
        {
            throw new System.Exception($"Got {text}.");
        }
    }

    private static int Extracted(int price) => price * 2;
}
