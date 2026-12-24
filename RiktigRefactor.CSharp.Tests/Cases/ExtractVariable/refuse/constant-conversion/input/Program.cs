using System;

class Program
{
    static void Main()
    {
        byte small = /*[*/1 + 2/*]*/;
        if (small != 3)
        {
            throw new Exception("Expected 3.");
        }
    }
}
