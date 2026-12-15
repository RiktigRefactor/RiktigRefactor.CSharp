using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var numbers = new[] { 1, 5, 2, 8 };
        var limit = 3;
        var large = Extracted(numbers, limit);
        if (string.Join(",", large) != "5,8")
        {
            throw new Exception($"The numbers above 3 should be 5,8, but are {string.Join(",", large)}.");
        }
    }

    private static System.Collections.Generic.IEnumerable<int> Extracted(int[] numbers, int limit) => numbers.Where(n => n > limit);
}
