using System;
using System.Linq;

class RangeAttribute : Attribute
{
    public /*|*/RangeAttribute(int first, int last) => Text = $"{first}-{last}";

    public string Text { get; }
}

[Range(1, 2)]
class Marked;

class Program
{
    static void Main()
    {
        Check(typeof(Marked).CustomAttributes.Single().ConstructorArguments[0].Value!, 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
