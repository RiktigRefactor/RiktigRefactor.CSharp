// ATTACK m0 -
// ATTACK m1 -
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
    static void M0(int? v)
    {
        
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            _ = v.Q is 0;
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(int? v)
    {
        
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            if (v.Q == 0) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new int?[] { 0, 1, 2, null }) M0(x);
        foreach (var x in new int?[] { 0, 1, 2, null }) M1(x);
    }
}
