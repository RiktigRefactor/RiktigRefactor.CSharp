class Program
{
    public static (int, int) Both(int number)
    {
        return (/*|*/number, number + 1);
    }

    static int Score()
    {
        var (first, second) = Both(5);
        return second;
    }

    static void Main()
    {
        Check(((int, int))typeof(Program).GetMethod("Both")!.Invoke(null, [Score()])!, (6, 7));
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
