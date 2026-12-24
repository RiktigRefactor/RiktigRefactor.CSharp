using System;

class RowAttribute(params object[] values) : Attribute
{
    public object[] Values => values;
}

class Program
{
    [Row(5, 3)]
    public static int /*|*/Minus(int left, int right) => left - right;

    static void Main()
    {
        var method = typeof(Program).GetMethod("Minus")!;
        var row = (RowAttribute)Attribute.GetCustomAttribute(method, typeof(RowAttribute))!;
        Check(method.Invoke(null, row.Values)!, 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
