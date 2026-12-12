class Program
{
    static void Main()
    {
        var price = 3;
        /*[*/var text = nameof(price) + price;/*]*/
        if (text != "price3")
        {
            throw new System.Exception("The text should be price3.");
        }
    }
}
