using System;
using System.Linq;

class Program
{
    static int Sum<T>(int[] numbers)
        => (from number in numbers select /*[*/number + 1/*]*/).Sum();

    static void Main()
    {
        if (Sum<string>([1, 2]) != 5)
        {
            throw new Exception("wrong sum");
        }
    }
}
