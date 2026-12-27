class Program
{
    static string Here([System.Runtime.CompilerServices.CallerMemberName] string name = "") => name;

    static string Total()
    {
        return /*[*/Here()/*]*/;
    }

    static void Main()
    {
        Check(Total(), "Total");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
