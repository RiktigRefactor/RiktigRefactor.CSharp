class Pricing
{
    public static int /*|*/Double(int value) => value * 2;
}

static class Rules
{
    public static int /*keep:|*/Twice(int value) => value * 2;
}

class Shop
{
    public Pricing Pricing { get; } = new Pricing();

    public int Price() => Pricing.Double(21);
}

class Program
{
    static void Main()
    {
        if (new Shop().Price() != 42)
        {
            throw new System.Exception("wrong price");
        }
    }
}
