partial class Program
{
    static int Total(int price)
    {
        return price + /*[*/5/*]*/;
    }

    static void Main()
    {
        Check(Score(), 15);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
