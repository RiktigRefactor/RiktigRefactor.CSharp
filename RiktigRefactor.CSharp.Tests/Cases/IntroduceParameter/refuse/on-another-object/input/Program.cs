class Program
{
    int _rate;

    int Total(int price)
    {
        return /*[*/_rate/*]*/ * price;
    }

    int Sell(Program other) => other.Total(2);

    static void Main()
    {
        Check(new Program { _rate = 1 }.Sell(new Program { _rate = 5 }), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
