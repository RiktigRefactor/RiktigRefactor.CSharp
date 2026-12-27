class Program
{
    class Price
    {
        public static int Compared;

        public static bool operator ==(Price? left, Price? right) { Compared++; return ReferenceEquals(left, right); }

        public static bool operator !=(Price? left, Price? right) => !(left == right);

        public override bool Equals(object? other) => ReferenceEquals(this, other);

        public override int GetHashCode() => 0;
    }

    static int Run(Price price)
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
