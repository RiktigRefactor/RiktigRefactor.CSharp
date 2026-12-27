class Program
{
    static string Total(int price) => "one" + /*[*/2/*]*/;

    static string Total(params object[] all) => "many";

    static void Main()
    {
        Check(Total(1), "one2");
        Check(Total(1, 5), "many");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
