class Program
{
    static int Total(int price) => price * /*[*/2/*]*/;

    static void Main()
    {
        System.Func<int, int> total = Total;
        Check(total(2), 4);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
