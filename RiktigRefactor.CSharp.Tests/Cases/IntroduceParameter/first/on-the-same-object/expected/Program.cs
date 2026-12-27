class Program
{
    int _rate = 3;

    int Total(int price, int tax)
    {
        return tax * price;
    }

    int Twice(int price) => Total(price, this._rate) + this.Total(price, this._rate);

    static void Main()
    {
        Check(new Program().Twice(2), 12);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
