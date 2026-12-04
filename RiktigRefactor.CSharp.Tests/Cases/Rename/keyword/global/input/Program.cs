using System;
using /*|*/I = Inner;

namespace Inner
{
    class Helper
    {
        public static string Name => "inner";
    }
}

class Helper
{
    public static string Name => "global";
}

class Program
{
    static void Main()
    {
        Console.WriteLine(I::Helper.Name);
    }
}
