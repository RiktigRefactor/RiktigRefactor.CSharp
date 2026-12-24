// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
class P
{
    static T Id<T>(T t) => t;
    static void Go<T>(List<Delegate> list)
    {
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write("e");
            }
            else
            {
                Console.Write("o");
            }
            /*@a*/list.Add((Func<T, T>)Id<T>);
        }
    }
    static void Main()
    {
        var list = new List<Delegate>();
        Go<int>(list);
        Console.WriteLine(ReferenceEquals(list[0], list[1]));
        static int Loc(int x) => x;
        var l2 = new List<Func<int, int>>();
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write("e");
            }
            else
            {
                Console.Write("o");
            }
            /*@b*/l2.Add(Loc);
        }
        Console.WriteLine(ReferenceEquals(l2[0], l2[1]));
    }
}
