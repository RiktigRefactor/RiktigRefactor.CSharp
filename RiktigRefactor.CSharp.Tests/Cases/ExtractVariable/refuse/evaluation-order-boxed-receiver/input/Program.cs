using System;

[Flags]
enum Access
{
    None = 0,
    Read = 1,
    Write = 2,
}

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static void Main()
    {
        var granted = Access.Read;
        Access Escalate()
        {
            granted |= Access.Write;
            return Access.Write;
        }

        Expect("False", (granted.HasFlag(/*[*/Escalate()/*]*/)).ToString());
    }
}
