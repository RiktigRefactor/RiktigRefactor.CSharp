using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var sums = from /*|*/first in new[] { 1, 2 }
                   let second = first + 1
                   orderby second descending
                   select first + second;
        Console.WriteLine(string.Join(" ", sums));
        if (string.Join(" ", sums) != "5 3") throw new Exception("Unexpected query result.");
    }
}
