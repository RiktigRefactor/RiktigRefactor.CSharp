using System;
using System.Runtime.CompilerServices;

unsafe class Program
{
    static void Double(in int number) => Unsafe.AsRef(in number) *= 2;

    static void Main()
    {
        var number = 1;
        delegate*<in int, void> change = &Double;
        /*[*/change(in number);/*]*/
        if (number != 2)
        {
            throw new Exception("Expected the call to double the variable.");
        }
    }
}
