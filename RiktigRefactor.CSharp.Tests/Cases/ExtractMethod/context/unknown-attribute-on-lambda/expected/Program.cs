using System;

[AttributeUsage(AttributeTargets.Method)]
class TracedAttribute : Attribute
{
}

class Program
{
    static void Main()
    {
        Func<int, int> twice = [Traced] (value) => Extracted(value);
        if (twice(4) != 8)
        {
            throw new Exception("The result should be 8.");
        }
    }

    private static int Extracted(int value) => value * 2;
}
