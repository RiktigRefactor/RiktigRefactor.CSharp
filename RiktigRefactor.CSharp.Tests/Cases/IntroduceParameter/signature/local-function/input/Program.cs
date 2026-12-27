class Program
{
    static int Total(int price)
    {
        return Twice() + Twice();

        int Twice()
        {
            return price * /*[*/2/*]*/;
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
