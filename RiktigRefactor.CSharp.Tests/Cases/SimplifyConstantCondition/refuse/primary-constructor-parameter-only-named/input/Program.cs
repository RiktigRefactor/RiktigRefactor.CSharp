using System;

class Program
{
    static void Main()
    {
        Check(new Size(1).Equals(new Size(2)), false);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

struct Size(int width)
{
    public string Get()
    {
        /*|*/if (false)
        {
            return width.ToString();
        }

        return nameof(width);
    }
}
