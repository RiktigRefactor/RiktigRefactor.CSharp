using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var sums = from number in new[] { 1, 2 }
                   let second = number + 1
                   orderby second descending
                   select number + second;
        Console.WriteLine(string.Join(" ", sums));
        if (string.Join(" ", sums) != "5 3") throw new Exception("Unexpected query result.");
    }
}
