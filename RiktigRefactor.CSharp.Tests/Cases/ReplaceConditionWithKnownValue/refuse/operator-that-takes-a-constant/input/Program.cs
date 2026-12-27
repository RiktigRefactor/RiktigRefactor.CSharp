class Program
{
    struct Total
    {
        public static string operator +(Total total, byte tax) => "byte";

        public static string operator +(Total total, long tax) => "long";
    }

    static string Pick(int count)
    {
        if (count == 0)
        {
            return new Total() + (/*[*/count != 0/*]*/ ? 1 : 2);
        }

        return "";
    }

    static void Main()
    {
        Check(Pick(0), "long");
        Check(Pick(1), "");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
