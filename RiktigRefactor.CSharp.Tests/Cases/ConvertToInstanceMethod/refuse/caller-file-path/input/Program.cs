class Program
{
    static void Main()
    {
        var file = Pricing.Report(new Order());
        if (file != "Pricing.cs")
        {
            throw new System.Exception($"Got {file}.");
        }
    }
}
