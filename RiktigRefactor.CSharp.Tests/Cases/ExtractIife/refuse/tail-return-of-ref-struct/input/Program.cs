using System;

class Program
{
    static ReadOnlySpan<char> Trim(string text)
    {
        /*[*/if (text.Length < 3)
        {
            return text;
        }

        return text.AsSpan(0, 3);/*]*/
    }

    static void Main()
    {
        if (Trim("abcdef").Length != 3 || Trim("ab").Length != 2)
        {
            throw new Exception("The text should have at most 3 characters.");
        }
    }
}
