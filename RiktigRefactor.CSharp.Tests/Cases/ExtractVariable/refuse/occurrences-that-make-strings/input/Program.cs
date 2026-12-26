using System;

class Program
{
    static bool IsSame(string name)
    {
        object first = /*[*/name + "!"/*]*/;
        object second = name + "!";
        return first == second;
    }

    static void Main() => Check(IsSame("a"), false);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
