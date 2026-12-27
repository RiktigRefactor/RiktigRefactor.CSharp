class Program
{
    static int Power(int exponent, int tax) => exponent == 0 ? 1 : tax * Power(exponent - 1, 3);

    static void Main()
    {
        Check(Power(4, 3), 81);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
