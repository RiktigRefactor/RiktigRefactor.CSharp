class Program
{
    static string Show(dynamic shop) => shop.Pay(/*[*/5/*]*/);

    public class Shop
    {
        public string Pay(byte price) => "paid";
    }

    static void Main()
    {
        Check(Show(new Shop()), "paid");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
