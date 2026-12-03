class Program
{
    static void Main()
    {
        var price = 4;
        var total = Helpers./*|*/Triple(price) + 1;
        if (total != 13)
        {
            throw new System.Exception($"Expected 13 but got {total}.");
        }
    }
}
