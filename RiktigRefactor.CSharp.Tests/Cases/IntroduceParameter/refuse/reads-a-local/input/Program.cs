class Program
{
    static int rate = 1;

    static int Total(int price)
    {
        var rate = 3;
        return price * /*[*/rate/*]*/;
    }

    static void Main()
    {
        Check(Total(2), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
