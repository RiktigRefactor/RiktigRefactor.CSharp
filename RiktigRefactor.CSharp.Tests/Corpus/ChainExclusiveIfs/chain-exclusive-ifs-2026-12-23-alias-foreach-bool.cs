// ATTACK m0 -
// ATTACK m1 -
// ATTACK m2 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X
{
    public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this in bool x) { Unsafe.AsRef(in x) = false; return System.Linq.Enumerable.Empty<int>().GetEnumerator(); }
    extension(ref int? s) { public int Q { get { s = 2; return 0; } } }
    extension(ref char s) { public int R { get { s = 'b'; return 0; } } }
}
class P
{
    static void M0(bool v)
    {
        
        /*@m0*/if (v == true)
        {
            Console.WriteLine("M0 first");
            foreach (var x in v) { }
        }
        if (v == false)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(bool v)
    {
        
        /*@m1*/if (v == true)
        {
            Console.WriteLine("M1 first");
            foreach (int x in v) { }
        }
        if (v == false)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void M2(bool v)
    {
        
        /*@m2*/if (v == true)
        {
            Console.WriteLine("M2 first");
            foreach (var _ in v) ;
        }
        if (v == false)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new bool[] { true, false }) M0(x);
        foreach (var x in new bool[] { true, false }) M1(x);
        foreach (var x in new bool[] { true, false }) M2(x);
    }
}
