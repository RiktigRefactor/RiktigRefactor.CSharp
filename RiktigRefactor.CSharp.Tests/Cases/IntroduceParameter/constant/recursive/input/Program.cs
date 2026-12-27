class Program
{
    static int Power(int exponent) => exponent == 0 ? 1 : /*[*/3/*]*/ * Power(exponent - 1);

    static void Main()
    {
        Check(Power(4), 81);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
