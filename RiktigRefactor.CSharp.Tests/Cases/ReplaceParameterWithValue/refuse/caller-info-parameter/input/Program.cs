using System.Runtime.CompilerServices;

class Program
{
    static string Where(string label, [CallerMemberName] string /*|*/member = "")
    {
        return label + member;
    }

    static void Main()
    {
        Check(Where("a", "Main"), "aMain");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
