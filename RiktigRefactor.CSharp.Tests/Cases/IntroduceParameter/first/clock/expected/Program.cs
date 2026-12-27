class Program
{
    static int Ticks;

    static int Now() => ++Ticks;

    static string Stamp(string text, int tax)
    {
        var stamped = text + "@" + tax;
        return stamped;
    }

    static void Main()
    {
        Check(Stamp("a", Now()), "a@1");
        Check(Stamp("b", Now()) + Stamp("c", Now()), "b@2c@3");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
