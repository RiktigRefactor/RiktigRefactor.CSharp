using System;

class Program
{
    static int Half() => 2;

    static void Main()
    {
        long total = /*[*/Half()/*]*/;
        if (total != 2)
        {
            throw new Exception("Expected 2.");
        }
    }
}
