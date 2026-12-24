// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static bool F2(int v) { Console.WriteLine("cond"); return v > 100; }
    static void Show(string s) { Console.WriteLine(s.Length + ":" + string.Join(",", s.Select(ch => (int)ch))); }
    static void Chk(object? v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine(e.Replace("\n", "|").Replace(" ", "") + "=" + v);
    static HashSet<Delegate> set = new();
    static void Reg(Func<int> f, [CallerArgumentExpression("f")] string e = "") { set.Add(f); Console.WriteLine(set.Count); }
    class Dz : IDisposable { public void Dispose() => Console.WriteLine("disp"); }
    static void Run(bool c)
    {
        int n = 0; 
        /*@a*/if (c)
        {
            n++;
            Show("s" + n);
        }
        else if (F2(n))
        {
            n += 5;
            Show("s" + n);
        }
        else
        {
                n--;
                Show("s" + n);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
