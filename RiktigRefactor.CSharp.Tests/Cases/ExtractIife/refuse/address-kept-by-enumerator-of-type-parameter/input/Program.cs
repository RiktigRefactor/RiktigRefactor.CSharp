using System;
using System.Collections;
using System.Collections.Generic;

struct Numbers : IEnumerable<int>
{
    static unsafe Numbers* saved;
    public int Count;

    public unsafe IEnumerator<int> GetEnumerator()
    {
        fixed (Numbers* self = &this)
            saved = self;
        return new List<int> { 1, 2 }.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public static unsafe void SetThroughPointer() => saved->Count = 99;
}

class Program
{
    static void Main()
    {
        int count = CountAfter(new Numbers { Count = 1 }, Numbers.SetThroughPointer, numbers => numbers.Count);
        Console.WriteLine(count);
        if (count != 99)
            throw new Exception("write through pointer not seen: " + count);
    }

    static int CountAfter<T>(T numbers, Action change, Func<T, int> count)
        where T : IEnumerable<int>
    {
        foreach (int number in numbers)
            Console.WriteLine(number);
        int result;
        /*[*/change();
        result = count(numbers);/*]*/
        return result;
    }
}
