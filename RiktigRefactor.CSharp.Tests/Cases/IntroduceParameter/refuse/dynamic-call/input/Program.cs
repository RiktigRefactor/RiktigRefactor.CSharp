class Program
{
    public int Total(int price) => price * /*[*/2/*]*/;

    static void Main()
    {
        dynamic program = new Program();
        Check(program.Total(3), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
