class Program
{
    static int tax = 9;

    static int Total(int price) => price * /*[*/2/*]*/ + tax;

    static void Main()
    {
        Check(Total(1), 11);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
