// ATTACK self -
// ATTACK a -
// ATTACK b -
// ATTACK c - --allow-caller-info-changes
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Collections;

static class X
{
    public static T Check<T>(this T v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("ext:" + e); return v; }
    public static IEnumerator<int> GetEnumerator(this Src s, [CallerArgumentExpression("s")] string e = "") { Console.WriteLine("enum:" + e); yield return 1; }
    public static void Deconstruct(this Src s, out int a, out int b, [CallerArgumentExpression("s")] string e = "") { Console.WriteLine("dec:" + e); a = b = 0; }
    public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this Src s, [CallerArgumentExpression("s")] string e = "") { Console.WriteLine("await:" + e); return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); }
    public static Src Select(this Src s, Func<int, int> f, [CallerArgumentExpression("f")] string e = "") { Console.WriteLine("select:" + e); f(1); return s; }
    public static Src Where(this Src s, Func<int, bool> f, [CallerArgumentExpression("f")] string e = "") { Console.WriteLine("where:" + e); f(1); return s; }
    extension(Src s)
    {
        public Src Ext14([CallerArgumentExpression(nameof(s))] string e = "") { Console.WriteLine("ext14:" + e); return s; }
    }
}
class Src
{
    public Action? A;
    public Src() { }
    public Src(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("ctor:" + e); a(); }
    public int this[Action a, [CallerArgumentExpression("a")] string e = ""] { get { Console.WriteLine("idx:" + e); a(); return 0; } set { Console.WriteLine("idxset:" + e); a(); } }
    public int this[int a, [CallerArgumentExpression("a")] string e = ""] { get { Console.WriteLine("idxi:" + e); return 0; } set { Console.WriteLine("idxiset:" + e); } }
    public static Src Make(Action a) { a(); return new Src(); }
    public void Check2(int a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("c2:" + e); }
    public static Src Of(int a) { return new Src(); }
}
class Coll : IEnumerable
{
    public void Add(Action a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("add:" + e); a(); }
    public void Add(int a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("addi:" + e); }
    public IEnumerator GetEnumerator() { yield break; }
}
class Derived : Src
{
    public Derived(bool p, bool q) : base(() =>
    {

    }) { }
}
[InterpolatedStringHandler]
ref struct Hnd
{
    public Hnd(int a, int b) { }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("hole:" + e); }
}

partial class P
{

    static bool T(string s) { Console.WriteLine("T:" + s); return true; }
    static bool F(string s) { Console.WriteLine("F:" + s); return false; }
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }

    static void Hn(Hnd h) { }
    static void Nop() { }
    static void Par(int a, [CallerArgumentExpression("a")] string e = "", params int[] rest) { Console.WriteLine("par:" + e); }
    void Self() { bool p = true;
        /*@self*/if (p)
        {
            if (p)
            {
                this
                    .Check();
            }
        }
    }

    static void Main()
    {

        bool p = true, q = true; var src = new Src();
        void LocalCheck(int a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("local:" + e); }
        void LocalCheck2(string a, [CallerArgumentExpression("a")] string e = "") { Console.WriteLine("local:" + e + "|" + a); }
        {
            /*@a*/if (p)
            {
                if (q)
                {
                    LocalCheck2("""
                            a
                          b
                          """);
                }
            }
        }
        {
            /*@b*/if (p)
                if (q)
                {
                    LocalCheck2("""
                            a
                          b
                          """);
                }
        }
        {
            /*@c*/if (p)
            {
                if (q)
                {
                    LocalCheck2("""
                            a
                          b
                          """);
                }
            }
        }

    }
}
