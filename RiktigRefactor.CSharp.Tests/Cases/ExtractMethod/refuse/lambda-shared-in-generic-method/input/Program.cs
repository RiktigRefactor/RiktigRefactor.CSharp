using System;

class Program
{
    static bool LambdasShareATarget<T>()
    {
        Func<int> one = () => 1;
        /*[*/Func<int> two = () => 2;/*]*/
        return ReferenceEquals(one.Target, two.Target);
    }

    static void Main()
    {
        if (!LambdasShareATarget<int>())
        {
            throw new Exception("The lambdas of a generic method should share the object the compiler keeps them in.");
        }
    }
}
