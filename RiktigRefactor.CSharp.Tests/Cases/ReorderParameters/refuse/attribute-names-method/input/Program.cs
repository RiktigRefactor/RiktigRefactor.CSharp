using System;

class UsesAttribute(string method, params object[] values) : Attribute
{
    public string Method => method;

    public object[] Values => values;
}

class Program
{
    public static int /*|*/Minus(int left, int right) => left - right;

    [Uses(nameof(Minus), 5, 3)]
    static void Test()
    {
    }

    static void Main()
    {
        var uses = (UsesAttribute)Attribute.GetCustomAttribute(((Action)Test).Method, typeof(UsesAttribute))!;
        Check(typeof(Program).GetMethod(uses.Method)!.Invoke(null, uses.Values)!, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
