using System;

class Program
{
    static void Main()
    {
        double /*|*/half = 1;
        var result = half / 2;
        if (result != 0.5)
        {
            throw new Exception("result " + result);
        }
    }
}
