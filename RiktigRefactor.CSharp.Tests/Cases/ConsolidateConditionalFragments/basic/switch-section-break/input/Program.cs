using System;

class Program
{
    static string Run(int kind, bool isLong)
    {
        var result = "";
        switch (kind)
        {
            case 1:
                /*|*/if (isLong)
                {
                    result += "long";
                    break;
                }
                else
                {
                    result += "short";
                    break;
                }

            default:
                result += "other";
                break;
        }

        return result;
    }

    static void Main()
    {
        Check(Run(1, true) + Run(1, false) + Run(2, true), "longshortother");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
