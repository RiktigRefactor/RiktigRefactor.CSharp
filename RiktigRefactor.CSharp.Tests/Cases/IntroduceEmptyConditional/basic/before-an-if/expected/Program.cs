class Program
{
    static int Cost(int age, string? kind)
    {
        var price = 35;
        // Children go free.
        if (kind is null)
        {
        }
        else
        {
        }
        if (age < 6)
        {
            price = 0;
        }

        return price;
    }

    static void Main()
    {
        Check(Cost(5, null), 0);
        Check(Cost(9, "night"), 35);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
