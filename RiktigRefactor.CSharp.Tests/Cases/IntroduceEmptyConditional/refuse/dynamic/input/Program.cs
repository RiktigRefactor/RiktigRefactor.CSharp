class Program
{
    class Price
    {
        public static int Compared;

        public static bool operator ==(Price left, int right) { Compared++; return false; }

        public static bool operator !=(Price left, int right) => true;

        public override bool Equals(object? other) => false;

        public override int GetHashCode() => 0;
    }

    static int Run(dynamic price)
    {
        /*|*/return Price.Compared;
    }

    static void Main()
    {
        Check(Run(new Price()), 0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
