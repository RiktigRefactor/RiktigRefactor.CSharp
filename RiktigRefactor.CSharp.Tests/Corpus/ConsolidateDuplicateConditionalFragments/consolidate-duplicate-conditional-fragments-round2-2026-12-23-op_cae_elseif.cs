// ATTACK a - --allow-caller-info-changes
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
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
            Chk(n +
                1);
        }
        else if (n > 5)
        {
            Chk(n +
                1);
        }
        else
        {
                n--;
                Chk(n +
                    1);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
