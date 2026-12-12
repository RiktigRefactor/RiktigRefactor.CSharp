class Program
{
    static void Main()
    {
        var price = 3;
        /*[*/var text = nameof(price) + "!";/*]*/
        if (text != "price!" || price != 3)
        {
            throw new System.Exception("The text should be price!.");
        }
    }
}
