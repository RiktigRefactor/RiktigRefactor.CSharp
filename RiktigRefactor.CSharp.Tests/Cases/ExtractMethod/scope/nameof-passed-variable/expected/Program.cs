class Program
{
    static void Main()
    {
        var price = 3;
        string? text = Extracted(price);
        if (text != "price3")
        {
            throw new System.Exception("The text should be price3.");
        }
    }

    private static string? Extracted(int price)
    {
        var text = nameof(price) + price;
        return text;
    }
}
