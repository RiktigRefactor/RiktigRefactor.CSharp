class Program
{
    static string Total(long price) => "one" + /*[*/2/*]*/;

    static string Total(int price, int count) => "two";

    static void Main()
    {
        Check(Total(1L), "one2");
        Check(Total(1), "one2");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
