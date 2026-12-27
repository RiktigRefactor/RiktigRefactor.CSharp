class Program
{
    int _rate = 3;

    int Total(int price)
    {
        return /*[*/this._rate/*]*/ * price;
    }

    int Twice(int price) => Total(price) + this.Total(price);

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
