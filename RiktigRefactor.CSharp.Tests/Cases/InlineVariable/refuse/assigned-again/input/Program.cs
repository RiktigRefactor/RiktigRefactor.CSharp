using System;

class Program
{
    static void Main()
    {
        var /*|*/count = 1;
        count = 5;
        var doubled = count * 2;
        if (doubled != 10)
        {
            throw new Exception("doubled " + doubled);
        }
    }
}
