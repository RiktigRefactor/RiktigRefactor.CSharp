class Program
{
    static int Reads;

    static int Read() => ++Reads;

    static int Total(int price)
    {
        return /*[*/price * 2/*]*/ + price;
    }

    static void Main()
    {
        int price = 50;
        Check(Total(Read()), 3);
        Check(Reads, 1);
        Check(price, 50);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
