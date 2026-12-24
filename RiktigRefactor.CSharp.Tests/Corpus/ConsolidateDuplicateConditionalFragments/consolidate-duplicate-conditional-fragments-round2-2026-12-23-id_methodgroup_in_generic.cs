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
    static void H<T>(bool c) { if (c) { Console.Write(""); Add((Func<T, T>)G<T>); } else { Console.Write(" "); Add((Func<T, T>)G<T>); } }
    static T G<T>(T t) => t;
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            H<int>(c);
        }
        else
        {
            n--;
            H<int>(c);
        }
        
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
