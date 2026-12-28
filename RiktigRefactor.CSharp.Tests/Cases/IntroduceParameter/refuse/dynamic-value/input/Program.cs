class Program
{
    static readonly dynamic Rate = 5;

    static int Total(int price)
    {
        return price + /*[*/Rate/*]*/;
    }

    static void Main()
    {
        Check(Total(10), 15);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
