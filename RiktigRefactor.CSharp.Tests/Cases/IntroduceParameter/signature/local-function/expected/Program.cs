class Program
{
    static int Total(int price)
    {
        return Twice(2) + Twice(2);

        int Twice(int tax)
        {
            return price * tax;
        }
    }

    static void Main()
    {
        Check(Total(3), 12);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
