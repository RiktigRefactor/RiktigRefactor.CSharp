class Program
{
    class Shop
    {
        public virtual int Total() => /*[*/1/*]*/;
    }

    class Discount : Shop
    {
        public override int Total() => 2;
    }

    static void Main()
    {
        Shop shop = new Discount();
        Check(shop.Total(), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
