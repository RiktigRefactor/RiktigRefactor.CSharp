using System;

class Program
{
    static void Main()
    {
        int /*|*/count;
        count = 3;
        var doubled = count * 2;
        if (doubled != 6)
        {
            throw new Exception("doubled " + doubled);
        }
    }
}
