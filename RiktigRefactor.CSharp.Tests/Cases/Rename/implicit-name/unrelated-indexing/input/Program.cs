using System;
using System.Linq;

class Basket
{
    public int /*|*/Count => 3;
}

class Program
{
    static void Main()
    {
        int[] numbers = [1, 2, 3];
        int[] more = [.. numbers, 4];
        var last = more[^1];
        var middle = more[1..^1];
        var isLong = numbers is [_, _, ..];
        var large = (from number in more where number > 2 select number).Count();
        if (new Basket().Count != numbers.Length || last != 4 || middle.Length != 2 || !isLong || large != 2)
        {
            throw new Exception("Expected 3 items.");
        }
    }
}
