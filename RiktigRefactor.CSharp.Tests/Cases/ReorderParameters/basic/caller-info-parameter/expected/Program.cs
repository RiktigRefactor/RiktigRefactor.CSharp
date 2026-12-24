using System;
using System.Runtime.CompilerServices;

class Program
{
    static string Note(int x, [CallerArgumentExpression(nameof(x))] string text = "", [CallerMemberName] string member = "") => $"{x} {member} {text}";

    static void Main()
    {
        Check(Note(1 + 1), "2 Main 1 + 1");
        Check(Note(3, "t", "m"), "3 m t");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
