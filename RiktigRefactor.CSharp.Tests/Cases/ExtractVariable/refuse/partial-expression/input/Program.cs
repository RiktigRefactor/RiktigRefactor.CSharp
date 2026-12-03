using System;

class Program
{
    static void Main()
    {
        var a = 1;
        var b = 2;
        var c = 3;
        var sum = a + /*[*/b + c/*]*/;
        if (sum != 6)
        {
            throw new Exception("Expected 6.");
        }
    }
}
