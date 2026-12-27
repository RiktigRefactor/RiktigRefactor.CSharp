class Program
{
    static int Count;

    struct Money
    {
        public static implicit operator Money(int amount) { Count++; return new Money(); }
    }

    static (Money, int) Both(int number)
    {
        return (/*|*/number, number);
    }

    static int Score()
    {
        var (money, number) = Both(5);
        return number;
    }

    static void Main()
    {
        Check(Score(), 5);
        Check(Count, 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
