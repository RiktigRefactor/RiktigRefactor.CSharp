using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var doubled = new[] { 1, 2, 3 }.Select(x => /*[*/x * 2/*]*/).ToArray();
        if (doubled.Sum() != 12)
        {
            throw new Exception($"The doubled values should add up to 12, but add up to {doubled.Sum()}.");
        }
    }
}
