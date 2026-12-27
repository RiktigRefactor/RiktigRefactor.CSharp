class Program
{
    class Shop
    {
        static int s_rate = 3;

        public static int Total()
        {
            return /*[*/s_rate/*]*/;
        }
    }

    static void Main()
    {
        Check(Shop.Total(), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
