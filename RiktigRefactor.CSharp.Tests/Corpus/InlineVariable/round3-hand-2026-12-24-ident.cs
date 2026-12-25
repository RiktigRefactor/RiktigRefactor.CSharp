// ATTACK arr -
// ATTACK box -
// ATTACK concat -
// ATTACK lam -
// ATTACK arr1 -
using System;
using System.Collections.Generic;
static class Program
{
    static void Main()
    {
        string s = "a", t = "b";
        int n = 5;
        var /*@arr*/a = new int[1];
        Console.WriteLine(ReferenceEquals(a, a));
        object /*@box*/b = n;
        Console.WriteLine(ReferenceEquals(b, b));
        var /*@concat*/c = s + t;
        Console.WriteLine(ReferenceEquals(c, c));
        Func<int> /*@lam*/l = () => 1;
        Console.WriteLine(ReferenceEquals(l, l));
        var /*@arr1*/a1 = new int[1];
        var list = new List<int[]>();
        for (int i = 0; i < 2; i++)
        {
            list.Add(a1);
        }
        Console.WriteLine(ReferenceEquals(list[0], list[1]));
    }
}
