using System;
using System.Collections.Generic;

public static class Runner
{
    public static int CountAfter<T>(T numbers, Action change, Func<T, int> count)
        where T : IEnumerable<int>
    {
        foreach (int number in numbers)
            Console.WriteLine(number);
        /*[*/change();
        int result = count(numbers);/*]*/
        return result;
    }
}
