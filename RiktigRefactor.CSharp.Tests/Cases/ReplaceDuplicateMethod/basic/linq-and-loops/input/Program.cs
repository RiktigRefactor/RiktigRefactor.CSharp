using System.Collections.Generic;
using System.Linq;

static class Stats
{
    public static int /*keep:|*/SumOfDoubles(List<int> numbers)
    {
        var total = numbers.Select(n => n * 2).Sum();
        foreach (var n in numbers)
        {
            total += n;
        }

        return total;
    }

    public static int /*|*/Score(List<int> values)
    {
        var sum = values.Select(v => v * 2).Sum();
        foreach (var v in values)
        {
            sum += v;
        }

        return sum;
    }
}

class Program
{
    static void Main()
    {
        if (Stats.Score(new List<int> { 1, 2 }) != 9)
        {
            throw new System.Exception("wrong score");
        }
    }
}
