using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        var number = 2;
        int sum = ((Func<int, int>)(static (number) =>
        {
            [DebuggerStepThrough]
            static int Twice(int value = 3) => 2 * value;
            var sum = Twice(number) + Twice();
            return sum;
        }))(number); // six more
        if (sum != 10)
        {
            throw new Exception("sum " + sum);
        }
    }
}
