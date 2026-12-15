using System;

class Program
{
    static void Main()
    {
        var first = 1;
        Func<int> readFirst = () => first;
        /*[*/var second = 2;
        Func<int> readSecond = () => second;/*]*/
        if (!ReferenceEquals(readFirst.Target, readSecond.Target) || readFirst() + readSecond() != 3)
        {
            throw new Exception("The lambdas should share the object that holds the variables they capture.");
        }
    }
}
