using System;

class Program
{
    static int Total(int price, int count)
    {
        var extracted = price /* each */ * count;
        Check(extracted, 6);
        if (extracted > 5)
        {
            return extracted + 1;
        }

        return extracted;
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
