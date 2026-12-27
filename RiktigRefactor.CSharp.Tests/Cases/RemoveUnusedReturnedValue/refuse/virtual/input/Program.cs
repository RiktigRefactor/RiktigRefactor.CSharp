class Program
{
    class Shop
    {
        public virtual (int, int) Both(int number)
        {
            return (/*|*/number, number);
        }
    }

    static int Score()
    {
        var (first, second) = new Shop().Both(5);
        return second;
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
