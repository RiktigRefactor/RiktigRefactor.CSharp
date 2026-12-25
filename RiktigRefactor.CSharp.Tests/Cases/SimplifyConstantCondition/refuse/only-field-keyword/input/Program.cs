using System;

class Program
{
    static void Main()
    {
        Check(System.Runtime.CompilerServices.Unsafe.SizeOf<Size>(), 8);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

struct Size
{
    public long Width
    {
        get
        {
            /*|*/if (false)
            {
                return field;
            }

            return 1;
        }
    }
}
