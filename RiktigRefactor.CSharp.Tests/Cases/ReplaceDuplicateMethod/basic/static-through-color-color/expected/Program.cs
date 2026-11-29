class Pricing
{
}

static class Rules
{
    public static int Twice(int value) => value * 2;
}

class Shop
{
    public Pricing Pricing { get; } = new Pricing();

    public int Price() => Rules.Twice(21);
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
