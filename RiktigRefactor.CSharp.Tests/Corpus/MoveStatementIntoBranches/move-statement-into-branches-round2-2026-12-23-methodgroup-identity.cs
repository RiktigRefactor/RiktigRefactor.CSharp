// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
class P
{
    static void S() { }
    void I() { }
    static void Main()
    {
        var list = new List<Action>();
        var list2 = new List<Action>();
        var list3 = new List<Delegate>();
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
            /*@a*/list.Add(S);
            if (i % 2 == 0)
            {
                Console.Write("e");
            }
            else
            {
                Console.Write("o");
            }
            /*@b*/list2.Add(new Action(S));
            if (i % 2 == 0)
            {
                Console.Write("e");
            }
            else
            {
                Console.Write("o");
            }
            /*@c*/list3.Add((Func<int, int>)Math.Abs);
        }
        Console.WriteLine();
        Console.WriteLine(ReferenceEquals(list[0], list[1]));
        Console.WriteLine(ReferenceEquals(list2[0], list2[1]));
        Console.WriteLine(ReferenceEquals(list3[0], list3[1]));
    }
}
