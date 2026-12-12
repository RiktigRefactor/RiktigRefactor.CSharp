class Program
{
    static void Main()
    {
        var price = 3;
        var text = Log.Expr(/*[*/price * 2/*]*/);
        if (text != "price * 2" && text != "Extracted(price)")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
