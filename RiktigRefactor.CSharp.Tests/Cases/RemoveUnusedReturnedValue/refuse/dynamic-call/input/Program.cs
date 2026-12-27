class Program
{
    public (int, int) Both(int number)
    {
        return (/*|*/number, number + 1);
    }

    static int Score()
    {
        var (first, second) = new Program().Both(5);
        return second;
    }

    static void Main()
    {
        dynamic program = new Program();
        Check(program.Both(Score()).ToString(), "(6, 7)");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
