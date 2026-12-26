using System;

class Program
{
    static int Read(int extra)
    {
        return Extracted(extra);
    }

    private static int Extracted(int extra)
    {
        using var source = new System.IO.StringReader("7");
        if (extra == 0)
        {
            return source.Read();
        }

        return source.Read() + extra;
    }

    static void Main()
    {
        if (Read(0) != '7' || Read(1) != '8')
        {
            throw new Exception("The character is wrong.");
        }
    }
}
