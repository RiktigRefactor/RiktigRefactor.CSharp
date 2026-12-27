class Program
{
    static int[] s_rates = [1, 2];

    static int Raise()
    {
        /*[*/s_rates[0]/*]*/ += 5;
        return s_rates[0];
    }

    static void Main()
    {
        Check(Raise(), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
