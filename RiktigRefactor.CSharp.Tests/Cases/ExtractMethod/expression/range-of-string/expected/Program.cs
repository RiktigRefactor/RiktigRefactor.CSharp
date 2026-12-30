using System;

class Program
{
    static string Quote(string line, int length)
    {
        var start = Extracted(line, length);
        return "'" + start + "'";
    }

    private static string Extracted(string line, int length) => line[..length];

    static void Main()
    {
        if (Quote("abcd", 2) != "'ab'")
        {
            throw new Exception("The text is wrong.");
        }
    }
}
