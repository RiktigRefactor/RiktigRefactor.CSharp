class Program
{
    int _rate = 2;

    int Price(bool isNew, int count)
    {
        if (count == 0)
        {
            return 0;
        }

        return count * _rate;
    }

    int _last;

    int Total(Program other)
    {
        var price = other.Price(false, 3);
        this._last = Price(true, 1);
        return price + _last;
    }

    static void Main()
    {
        Check(new Program().Total(new Program()), 8);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
