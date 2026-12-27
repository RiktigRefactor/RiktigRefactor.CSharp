class Program
{
    int _rate;

    Program() { _rate = /*[*/5/*]*/; }

    static void Main()
    {
        Check(new Program()._rate, 5);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
