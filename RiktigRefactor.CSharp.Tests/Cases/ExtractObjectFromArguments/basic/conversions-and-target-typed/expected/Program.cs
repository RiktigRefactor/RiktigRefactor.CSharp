class Program
{
    static string Show(Payment payment)
    {
        return payment.Amount + "/" + payment.Ratio + "/" + (payment.Note ?? "none");
    }

    static void Main()
    {
        Check(Show(new Payment(1, 2, null)), "1/2/none");
        Check(Show(new Payment('a', 3, "x")), "97/3/x");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

public record Payment(long Amount, double Ratio, string? Note);
