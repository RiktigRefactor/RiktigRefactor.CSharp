public class Order
{
    public int Quantity = 4;

    public string Describe()
    {
        var file = Log.File();
        var text = Log.Expr(this.Quantity);
        return file + " " + text;
    }
}
