class Program
{
    static string Name(){return/*[*/"Ana"/*]*/;}

    static void Main()
    {
        Check(Name(), "Ana");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
