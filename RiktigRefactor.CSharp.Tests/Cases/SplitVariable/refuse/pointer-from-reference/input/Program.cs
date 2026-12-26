using System;

class Program
{
    static void Main()
    {
        unsafe
        {
            var number = 1;
            var pointer = (int*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref number);
            /*|*/number = 2;
            Check(number + *pointer, 4);
        }
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
