class Program
{
    static int Total(int price, int count)
    {
        return /*[*/price * 2/*]*/ + count;
    }

    static void Main()
    {
        var price = 5;
        Check(Total(price, price = 7), 17);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
