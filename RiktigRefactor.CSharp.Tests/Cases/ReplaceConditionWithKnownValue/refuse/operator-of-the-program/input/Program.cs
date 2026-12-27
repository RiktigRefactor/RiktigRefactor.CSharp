class Program
{
    class Odd
    {
        public static bool operator ==(Odd left, Odd? right) => true;

        public static bool operator !=(Odd left, Odd? right) => true;

        public override bool Equals(object? other) => true;

        public override int GetHashCode() => 0;
    }

    static int Pick(Odd odd)
    {
        if (odd == null)
        {
            return /*[*/odd != null/*]*/ ? 1 : 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(new Odd()), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
