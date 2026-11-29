class Counter
{
    int count = 2;

    public string Describe() => /*[*/Log.Expr(count)/*]*/;
}

class Program
{
    static void Main()
    {
        var text = new Counter().Describe();
        if (text != "count")
        {
            throw new System.Exception($"Got {text}.");
        }
    }
}
