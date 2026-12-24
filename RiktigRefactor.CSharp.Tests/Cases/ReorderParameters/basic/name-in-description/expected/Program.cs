using System;
using System.ComponentModel;

[Description("Get the difference")]
class Program
{
    static int Get(int right, int left) => left - right;

    static void Main() => Check(Get(3, 5), 2);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
