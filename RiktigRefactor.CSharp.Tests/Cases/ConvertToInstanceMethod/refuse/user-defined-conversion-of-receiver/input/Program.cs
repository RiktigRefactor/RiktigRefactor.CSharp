class Order
{
    public int Total;
}

class Draft
{
    public static implicit operator Order(Draft draft) => new Order { Total = 3 };
}

class Program
{
    static int /*|*/TotalOf(Order order) => order.Total;

    static void Main()
    {
        Check(TotalOf(new Draft()), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
