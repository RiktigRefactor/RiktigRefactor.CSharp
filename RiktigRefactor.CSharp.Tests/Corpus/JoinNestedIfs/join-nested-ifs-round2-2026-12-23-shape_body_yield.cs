// ATTACK v1111 -
using System;
using System.Collections.Generic;
using System.Linq;


partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }


    static int t = 100; static object lk = new object(); static int[] arr = { 1 };
    const bool KT = true; const int KI = 1;
    static bool Set(out int v) { v = 7; return true; }
    class D : IDisposable { string n; public D(string n) { this.n = n; } public void Dispose() { Console.WriteLine("dispose " + n); } }

    static void Main()
    {

        Gov1111();
        static void Gov1111()
        {
            bool x = true, a = true, b = true, c = true; object o = 3; P.t = 100;
            foreach (var z in It()) W(z); IEnumerable<int> It() { /*@v1111*/if (a) { if (b) { yield return 1; yield return 2; } } yield return 3; }
        }

        Gov1101();
        static void Gov1101()
        {
            bool x = true, a = true, b = false, c = true; object o = 3; P.t = 100;
            foreach (var z in It()) W(z); IEnumerable<int> It() { if (a) { if (b) { yield return 1; yield return 2; } } yield return 3; }
        }

        Gov1011();
        static void Gov1011()
        {
            bool x = true, a = false, b = true, c = true; object o = 3; P.t = 100;
            foreach (var z in It()) W(z); IEnumerable<int> It() { if (a) { if (b) { yield return 1; yield return 2; } } yield return 3; }
        }

        Gov0110();
        static void Gov0110()
        {
            bool x = false, a = true, b = true, c = false; object o = 3; P.t = 100;
            foreach (var z in It()) W(z); IEnumerable<int> It() { if (a) { if (b) { yield return 1; yield return 2; } } yield return 3; }
        }

    }
}
