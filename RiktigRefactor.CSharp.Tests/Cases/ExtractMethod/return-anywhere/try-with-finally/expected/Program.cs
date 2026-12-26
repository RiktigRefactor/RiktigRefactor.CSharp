using System;

class Program
{
    static string log = "";

    static int Read(string text)
    {
        try
        {
            return Extracted(text);
        }
        catch (FormatException)
        {
            log += "bad ";
        }
        finally
        {
            log += "done ";
        }

        return -1;
    }

    private static int Extracted(string text)
    {
        if (text == "")
        {
            return 0;
        }

        return int.Parse(text);
    }

    static void Main()
    {
        Check(Read("5"), 5);
        Check(Read(""), 0);
        Check(Read("x"), -1);
        Check(log, "done done bad done ");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
