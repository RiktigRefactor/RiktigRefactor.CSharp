// ATTACK a - --allow-caller-info-changes
// ATTACK b - --allow-caller-info-changes
// ATTACK c - --allow-caller-info-changes
// ATTACK d - --allow-caller-info-changes
using System;
using System.Collections.Generic;
class D : IDisposable { string n; public D(string n) { this.n = n; } public void Dispose() => Console.WriteLine("dispose " + n); }
class P
{
    static int x = 1;
    static void Main()
    {
        var set = new HashSet<Action>();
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
            /*@a*/set.Add(() => Console.WriteLine());
        }
        Console.WriteLine(set.Count);
        for (int i = 0; i < 2; i++)
        {
            if (i % 2 == 0)
            {
                using var d = new D("a");
            }
            else
            {
                Console.Write("o");
            }
            /*@b*/Console.WriteLine("S");
        }
        for (int i = 0; i < 2; i++)
        {
            if (i % 2 == 0)
            {
                int x = 5;
                Console.WriteLine(x);
            }
            else
            {
                Console.Write("o");
            }
            /*@c*/x++;
        }
        Console.WriteLine(x);
        for (int i = 0; i < 2; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write("e");
            }
            else
            {
                Console.Write("o");
            }
            /*@d*/var q = i;
        }
    }
}
