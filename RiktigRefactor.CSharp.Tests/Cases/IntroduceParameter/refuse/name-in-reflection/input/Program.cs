class Program
{
    public static int Total(int price) => price * /*[*/2/*]*/;

    static void Main()
    {
        Check(typeof(Program).GetMethod("Total")!.Invoke(null, [3])!, 6);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
