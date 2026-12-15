using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var first = 1;
        Func<int> readFirst = () => first;
        List<Func<int>>? readers = ((Func<List<Func<int>>>)(static () =>
        {
            var second = 2;
            var readers = new List<Func<int>>();
            for (var i = 0; i < 2; i++)
            {
                readers.Add(() => second);
            }
            return readers;
        }))();

        if (readers[0] != readers[1] || !readers[0].Equals(readers[1]) || readers[0] == readFirst || readFirst() + readers[1]() != 3)
        {
            throw new Exception("Delegates made from the same lambda in one scope should be equal, and those of other lambdas should not.");
        }
    }
}
