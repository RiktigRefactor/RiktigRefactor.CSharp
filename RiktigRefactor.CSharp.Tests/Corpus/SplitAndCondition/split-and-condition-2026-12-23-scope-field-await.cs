// ATTACK a -
using System;
using System.Linq;
using System.Collections.Generic;
record R(int A);
class Q
{
    public int V = 3;
    public Q() { }
    public Q(out int v) { v = 7; }
    public bool M(out int v) { v = 7; return true; }
}
class P
{
    static int x = 100;
    static int Orig = x;
    static void Show() { Console.WriteLine(ReferenceEquals(x, Orig) || Equals(x, Orig)); }
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool Id(bool b) => b;
    static bool? NB() => null;
    static bool F(out int v) { v = 7; return true; }
    static bool F2(out int v, Func<int> f) { v = 7; return true; }
    static int H(out int v) { v = 7; return 7; }
    static List<int> L(out int v) { v = 7; return new List<int> { 1 }; }
    static void Main()
    {
        object o = 5;
        /*@a*/if (T("a") && System.Threading.Tasks.Task.FromResult(F(out var x)).Result)
        {
            Console.WriteLine("body");
        }
        x = default!;
        Show();
    }
}
