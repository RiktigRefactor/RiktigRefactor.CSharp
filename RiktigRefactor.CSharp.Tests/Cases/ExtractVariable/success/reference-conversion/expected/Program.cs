using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<int> Numbers() => [1, 2, 3];

    static string Describe(IEnumerable<int> values) => $"{values.GetType().Name} of {values.Count()}";

    static void Main()
    {
        var numbers = Numbers();
        var description = Describe(numbers);
        if (description != "List`1 of 3")
        {
            throw new Exception("Expected the list to be passed as it is.");
        }
    }
}
