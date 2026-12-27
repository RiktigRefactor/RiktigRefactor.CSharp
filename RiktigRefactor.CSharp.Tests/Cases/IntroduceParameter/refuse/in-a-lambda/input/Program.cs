class Program
{
    static System.Func<int> Maker() => () => /*[*/5/*]*/;

    static void Main()
    {
        Check(ReferenceEquals(Maker(), Maker()), true);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
