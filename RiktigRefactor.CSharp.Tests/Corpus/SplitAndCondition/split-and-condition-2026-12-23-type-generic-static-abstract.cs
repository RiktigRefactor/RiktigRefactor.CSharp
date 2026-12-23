// ATTACK a -
// ATTACK g -
using System;
struct U
{
    public bool V; public string N;
    public U(string n, bool v) { N = n; V = v; }
    public static U operator &(U a, U b) { Console.WriteLine("&" + a.N + b.N); return new U(a.N + b.N, a.V & b.V); }
    public static bool operator true(U a) { Console.WriteLine("true " + a.N); return a.V; }
    public static bool operator false(U a) { Console.WriteLine("false " + a.N); return !a.V; }
}
struct UC
{
    public bool V; public string N;
    public UC(string n, bool v) { N = n; V = v; }
    public static UC operator &(UC a, UC b) { Console.WriteLine("&" + a.N + b.N); return new UC(a.N + b.N, a.V & b.V); }
    public static bool operator true(UC a) { Console.WriteLine("true " + a.N); return a.V; }
    public static bool operator false(UC a) { Console.WriteLine("false " + a.N); return !a.V; }
    public static implicit operator bool(UC a) { Console.WriteLine("conv " + a.N); return a.V; }
}
struct C
{
    public bool V; public string N;
    public C(string n, bool v) { N = n; V = v; }
    public static implicit operator bool(C a) { Console.WriteLine("conv " + a.N); return a.V; }
}
class CT
{
    public bool V; public string N;
    public CT(string n, bool v) { N = n; V = v; }
    public static implicit operator bool(CT a) { Console.WriteLine("conv " + a.N); return a.V; }
    public static bool operator true(CT a) { Console.WriteLine("true " + a.N); return a.V; }
    public static bool operator false(CT a) { Console.WriteLine("false " + a.N); return !a.V; }
}
interface IB<T> where T : IB<T>
{
    static abstract T operator &(T a, T b);
    static abstract bool operator true(T a);
    static abstract bool operator false(T a);
}
struct UI : IB<UI>
{
    public bool V; public string N;
    public UI(string n, bool v) { N = n; V = v; }
    public static UI operator &(UI a, UI b) { Console.WriteLine("&" + a.N + b.N); return new UI(a.N + b.N, a.V & b.V); }
    public static bool operator true(UI a) { Console.WriteLine("true " + a.N); return a.V; }
    public static bool operator false(UI a) { Console.WriteLine("false " + a.N); return !a.V; }
}
class P
{
    static bool T(string s, bool r) { Console.WriteLine(s); return r; }
    static dynamic Dy(string s, object r) { Console.WriteLine(s); return r; }
    static bool? NB(string s, bool? r) { Console.WriteLine(s); return r; }
    static void Gen<X>(X a, X b) where X : IB<X>
    {
        /*@g*/if (a && b) Console.WriteLine("gen");
    }
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            /*@a*/if (T("p", p) && T("q", q))
                Console.WriteLine("body " + m);
            Gen(new UI("p", p), new UI("q", q));
        }
    }
}
