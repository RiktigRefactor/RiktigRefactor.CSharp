using System;

class Program
{
    static string TypeOf(Action<string> action) => "string";

    static string TypeOf(Action<object> action) => "object";

    static void Main()
    {
        Check(TypeOf(text =>
        {
            /*|*/if (false)
            {
                Console.WriteLine(text.Length);
            }
        }), "string");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
