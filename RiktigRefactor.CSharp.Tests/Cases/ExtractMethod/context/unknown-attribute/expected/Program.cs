using System;

[AttributeUsage(AttributeTargets.Method)]
class TracedAttribute : Attribute
{
}

class Program
{
    [Traced]
    static int Twice(int value)
    {
        return Extracted(value);
    }

    private static int Extracted(int value) => value * 2;

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new Exception("The result should be 8.");
        }
    }
}
