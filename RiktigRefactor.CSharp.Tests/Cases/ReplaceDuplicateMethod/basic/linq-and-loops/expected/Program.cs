using System.Collections.Generic;
using System.Linq;

static class Stats
{
    public static int SumOfDoubles(List<int> numbers)
    {
        var total = numbers.Select(n => n * 2).Sum();
        foreach (var n in numbers)
        {
            total += n;
        }

        return total;
    }
}

class Program
{
    static void Main()
    {
        if (Stats.SumOfDoubles(new List<int> { 1, 2 }) != 9)
        {
            throw new System.Exception("wrong score");
        }
    }
}
