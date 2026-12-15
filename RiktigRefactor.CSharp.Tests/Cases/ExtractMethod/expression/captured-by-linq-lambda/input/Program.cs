using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var numbers = new[] { 1, 5, 2, 8 };
        var limit = 3;
        var large = /*[*/numbers.Where(n => n > limit)/*]*/;
        if (string.Join(",", large) != "5,8")
        {
            throw new Exception($"The numbers above 3 should be 5,8, but are {string.Join(",", large)}.");
        }
    }
}
