using System;

class Program
{
    static void Main()
    {
        var a = 2;
        var b = 3;
        var /*|*/sum = a + b;
        var doubled = sum * 2;
        if (doubled != 10)
        {
            throw new Exception("doubled " + doubled);
        }
    }
}
