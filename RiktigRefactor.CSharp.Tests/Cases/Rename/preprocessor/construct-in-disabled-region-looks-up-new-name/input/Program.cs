using System;
using System.Collections;
using System.Collections.Generic;

class Numbers : IEnumerable<int>
{
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 1; }

    IEnumerator IEnumerable.GetEnumerator() { yield return 1; }

    public IEnumerator<int> /*|*/Doubled() { yield return 2; }
}

static class Program
{
    static void Main()
    {
        var doubled = new Numbers().Doubled();
        doubled.MoveNext();
        if (doubled.Current != 2)
        {
            throw new Exception();
        }

#if NEVER_DEFINED
        foreach (var number in new Numbers())
        {
            Console.WriteLine(number);
        }
#endif
    }
}
