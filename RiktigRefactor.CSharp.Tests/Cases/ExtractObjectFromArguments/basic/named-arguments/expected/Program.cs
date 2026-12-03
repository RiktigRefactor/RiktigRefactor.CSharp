class Program
{
    static string Quote(string sku, Line line)
    {
        return sku + "=" + line.Price * line.Qty;
    }

    static void Main()
    {
        Check(Quote("a", new Line(Qty: 2, Price: 5m)), "a=10");
        Check(Quote(sku: "b", new Line(Price: 3m, Qty: 3)), "b=9");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

public record Line(decimal Price, int Qty);
