class Program
{
    static (int, long?) Parts(int number)
    {
        var half = number / 2;
        return (/*|*/half, number == 0 ? null : number);
    }

    static object Take(int number)
    {
        (int half, object? whole) = Parts(number);
        return whole ?? "none";
    }

    static void Main()
    {
        Check(Take(4), 4L);
        Check(Take(0), "none");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
