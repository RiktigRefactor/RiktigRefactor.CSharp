using System;

class Program
{
    static int Total(int price, int count)
    {
        Check(price /* each */ * count, 6);
        if (/*[*/price * count/*]*/ > 5)
        {
            return (price*count) + 1;
        }

        return price *
            count;
    }

    static void Main() => Check(Total(2, 3), 7);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
