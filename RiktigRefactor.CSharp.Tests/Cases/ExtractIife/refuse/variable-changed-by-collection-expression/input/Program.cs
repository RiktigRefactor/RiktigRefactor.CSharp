using System;
using System.Collections;
using System.Runtime.CompilerServices;

class Program
{
    class Doubler : IEnumerable
    {
        public void Add(in int number) => Unsafe.AsRef(in number) *= 2;

        public IEnumerator GetEnumerator() => throw new NotSupportedException();
    }

    static void Main()
    {
        var number = 1;
        /*[*/Doubler doubler = [number];/*]*/
        if (number != 2 || doubler is null)
        {
            throw new Exception("Expected the collection to double the variable.");
        }
    }
}
