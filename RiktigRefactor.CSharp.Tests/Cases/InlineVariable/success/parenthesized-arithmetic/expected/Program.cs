using System;

class Program
{
    static void Main()
    {
        var a = 2;
        var b = 3;
        var doubled = (a + b) * 2;
        if (doubled != 10)
        {
            throw new Exception("doubled " + doubled);
        }
    }
}
