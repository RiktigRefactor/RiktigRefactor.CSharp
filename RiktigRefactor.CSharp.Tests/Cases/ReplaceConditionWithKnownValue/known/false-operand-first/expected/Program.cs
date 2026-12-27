class Program
{
    static int Cost(string kind, int age)
    {
        var price = 1;
        if (kind == "night")
        {
            if (false)
            {
                price = 0;
            }
        }

        return price;
    }

    static void Main()
    {
        Check(Cost("night", 5), 1);
        Check(Cost("day", 5), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
