partial class Program
{
    static (int, int) Both(int number)
    {
        return (/*|*/number, number);
    }

    static void Main()
    {
        Check(Score(), 5);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
