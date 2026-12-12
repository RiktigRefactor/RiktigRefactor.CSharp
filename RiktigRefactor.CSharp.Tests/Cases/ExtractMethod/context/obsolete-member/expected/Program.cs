using System;

class Program
{
    [Obsolete("Use Thrice.")]
    static int Twice(int value)
    {
        return Extracted(value);
    }

    private static int Extracted(int value) => value * 2;

    static void Main()
    {
#pragma warning disable CS0618
        if (Twice(4) != 8)
#pragma warning restore CS0618
        {
            throw new Exception("The result should be 8.");
        }
    }
}
