class Program
{
    static int Count;

    static int Next(int step = 1)
    {
        return /*[*/Program.Count/*]*/ + step;
    }

    static void Main()
    {
        Check(Next(Program.Count = 5), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
