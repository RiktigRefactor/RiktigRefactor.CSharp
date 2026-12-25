using System;

[AttributeUsage(AttributeTargets.Property)]
class TracedAttribute : Attribute
{
}

class Program
{
    [Traced]
    static int Eight
    {
        get
        {
            var four = 4;
            return Extracted(four);
        }
    }

    private static int Extracted(int four) => four * 2;

    static void Main()
    {
        if (Eight != 8)
        {
            throw new Exception("The result should be 8.");
        }
    }
}
