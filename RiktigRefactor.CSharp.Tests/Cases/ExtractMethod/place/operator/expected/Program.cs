class Money
{
    public int Cents;

    public static Money operator +(Money left, Money right)
    {
        var leftCents = left.Cents;
        var rightCents = right.Cents;
        return new Money { Cents = Extracted(leftCents, rightCents) };
    }

    private static int Extracted(int leftCents, int rightCents) => leftCents + rightCents;
}

class Program
{
    static void Main()
    {
        var sum = new Money { Cents = 5 } + new Money { Cents = 7 };
        if (sum.Cents != 12)
        {
            throw new System.Exception("The sum should be 12.");
        }
    }
}
