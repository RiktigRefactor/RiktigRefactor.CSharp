using System;

class Program
{
    static string Quote(string line, int length)
    {
        var start = /*[*/line[..length]/*]*/;
        return "'" + start + "'";
    }

    static void Main()
    {
        if (Quote("abcd", 2) != "'ab'")
        {
            throw new Exception("The text is wrong.");
        }
    }
}
