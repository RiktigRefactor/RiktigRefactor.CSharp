using System;
using System.Linq;

class Counter
{
    public int count;

    public int Compare(Counter other) => /*[*/new[] { other }.Select(@this => @this.count * 100 + count).Sum()/*]*/;
}

class Program
{
    static void Main()
    {
        var sum = new Counter { count = 1 }.Compare(new Counter { count = 7 });
        if (sum != 701)
        {
            throw new Exception($"The sum should be 701 but is {sum}.");
        }
    }
}
