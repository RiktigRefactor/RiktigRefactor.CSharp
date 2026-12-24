using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        var number = 2;
        /*[*/[DebuggerStepThrough]
        static int Twice(int value = 3) => 2 * value;
        var sum = Twice(number) + Twice(); // six more/*]*/
        if (sum != 10)
        {
            throw new Exception("sum " + sum);
        }
    }
}
