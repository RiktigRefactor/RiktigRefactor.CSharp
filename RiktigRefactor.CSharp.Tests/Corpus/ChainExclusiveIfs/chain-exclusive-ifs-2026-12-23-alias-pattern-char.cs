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
    static void M0(char v)
    {
        
        /*@m0*/if (v == 'a')
        {
            Console.WriteLine("M0 first");
            _ = v is { R: 0 };
        }
        if (v == 'b')
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(char v)
    {
        
        /*@m1*/if (v == 'a')
        {
            Console.WriteLine("M1 first");
            switch (v) { case { R: 0 }: break; }
        }
        if (v == 'b')
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new char[] { 'a', 'b' }) M0(x);
        foreach (var x in new char[] { 'a', 'b' }) M1(x);
    }
}
