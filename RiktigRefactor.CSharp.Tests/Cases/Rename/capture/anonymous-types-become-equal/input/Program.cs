using System;

class Program
{
    static void Main()
    {
        object point = new { /*|*/X = 1, Y = 2 };
        object other = new { Z = 1, Y = 2 };
        Console.WriteLine(point.Equals(other));
    }
}
