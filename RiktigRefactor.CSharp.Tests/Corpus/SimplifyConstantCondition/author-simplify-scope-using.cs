// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if (true)
        {
            using var d = new D();
            Console.WriteLine("in");
        }
        Console.WriteLine("after");
    }
    class D : IDisposable { public void Dispose() => Console.WriteLine("disposed"); }
}
