class Program
{
    static void Main()
    {
        var price = 3;
        var text = Log.Expr(/*[*/price * 2/*]*/);
        if (text != "price * 2")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
