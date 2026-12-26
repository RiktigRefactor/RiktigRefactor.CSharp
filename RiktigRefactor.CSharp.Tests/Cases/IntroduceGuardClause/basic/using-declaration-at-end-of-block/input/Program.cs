using System;

class Program
{
    static int Run(bool isOpen)
    {
        var text = new System.Text.StringBuilder();
        for (var round = 0; round < 1; round++)
        {
            /*|*/if (isOpen)
            {
                continue;
            }
            else
            {
                using var writer = new System.IO.StringWriter(text);
                writer.Write("ab");
            }
        }

        return text.Length;
    }

    static void Main()
    {
        Check(Run(true), 0);
        Check(Run(false), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
