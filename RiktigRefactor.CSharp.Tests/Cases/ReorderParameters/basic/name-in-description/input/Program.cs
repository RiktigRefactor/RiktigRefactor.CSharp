using System;
using System.ComponentModel;

[Description("Get the difference")]
class Program
{
    static int /*|*/Get(int left, int right) => left - right;

    static void Main() => Check(Get(5, 3), 2);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
