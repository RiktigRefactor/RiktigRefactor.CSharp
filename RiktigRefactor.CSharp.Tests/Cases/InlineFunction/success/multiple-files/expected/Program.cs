class Program
{
    static void Main()
    {
        var price = 4;
        int amount = price;
        var total = (amount * 3) + 1;
        if (total != 13)
        {
            throw new System.Exception($"Expected 13 but got {total}.");
        }
    }
}
