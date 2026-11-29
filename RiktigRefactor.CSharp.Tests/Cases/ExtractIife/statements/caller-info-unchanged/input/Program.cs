class Order
{
    public void Run(int price)
    {
        /*[*/var member = Log.Member();
        var file = Log.File();
        var line = Log.Line();
        var text = Log.Expr(price * 2);/*]*/
        if (member != "Run" || file != "Program.cs" || line <= 0 || text != "price * 2")
        {
            throw new System.Exception($"Got {member}, {file}, {line}, {text}.");
        }
    }
}

class Program
{
    static void Main() => new Order().Run(3);
}
