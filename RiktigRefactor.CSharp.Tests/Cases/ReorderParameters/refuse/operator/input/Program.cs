using System;

record struct Money(int Amount)
{
    public static Money operator /*|*/-(Money left, Money right) => new(left.Amount - right.Amount);
}

class Program
{
    static void Main()
    {
        Check((new Money(5) - new Money(3)).Amount, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
