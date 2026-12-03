using System;
/*|*/using Tools;

namespace Tools
{
    static class Extensions
    {
        public static int Twice(this int value) => value * 2;
    }
}

class Program
{
    static void Main()
    {
        if (4.Twice() != 8)
        {
            throw new Exception("Expected 8.");
        }
    }
}
