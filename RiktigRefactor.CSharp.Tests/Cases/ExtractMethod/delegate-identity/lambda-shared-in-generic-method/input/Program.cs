using System;
using System.Collections.Generic;

class Program
{
    static bool LambdasCompareAsTheyDid<T>()
    {
        Func<int> one = () => 1;
        /*[*/var twos = new List<Func<int>>();
        for (var i = 0; i < 2; i++)
        {
            twos.Add(() => 2);
        }/*]*/

        return twos[0] == twos[1] && twos[0].Equals(twos[1]) && one != twos[0] && one() + twos[1]() == 3;
    }

    static void Main()
    {
        if (!LambdasCompareAsTheyDid<int>() || !LambdasCompareAsTheyDid<string>())
        {
            throw new Exception("Delegates made from the same lambda should be equal, and those of other lambdas should not.");
        }
    }
}
