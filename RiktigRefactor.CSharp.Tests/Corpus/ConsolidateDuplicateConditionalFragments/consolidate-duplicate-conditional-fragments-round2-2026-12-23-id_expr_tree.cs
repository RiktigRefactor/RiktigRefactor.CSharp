// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static List<object> seen = new();
    static void Add(object o) { Console.WriteLine(seen.Any(s => ReferenceEquals(s, o)) + " " + seen.Contains(o)); seen.Add(o); }
    static void M() { }
    void I() { }
    static P inst = new P();
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Add((System.Linq.Expressions.Expression<Func<int>>)(() => 1));
        }
        else
        {
            n--;
            Add((System.Linq.Expressions.Expression<Func<int>>)(() => 1));
        }
        
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
