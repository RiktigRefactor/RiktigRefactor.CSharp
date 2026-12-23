// ATTACK m0 -
// ATTACK m2 -
// ATTACK m6 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
unsafe class P
{
    static string other = "zzz";
    static void Mut(string s) { fixed (char* p = s) *p = 'b'; }
    static unsafe void M0(string v)
    {
        
        /*@m0*/if (v == "a")
        {
            Console.WriteLine("M0 first");
            fixed (char* p = v) *p = 'b';
        }
        if (v == "b")
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static unsafe void M1(string v)
    {
        
        /*@m1*/if (v == "a")
        {
            Console.WriteLine("M1 first");
            MemoryMarshal.AsMemory(v.AsMemory()).Span[0] = 'b';
        }
        if (v == "b")
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static unsafe void M2(string v)
    {
        
        /*@m2*/if (v == "a")
        {
            Console.WriteLine("M2 first");
            Unsafe.AsRef(in v.GetPinnableReference()) = 'b';
        }
        if (v == "b")
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static unsafe void M3(string v)
    {
        
        /*@m3*/if (v == "a")
        {
            Console.WriteLine("M3 first");
            Unsafe.AsRef(in v.AsSpan()[0]) = 'b';
        }
        if (v == "b")
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static unsafe void M4(string v)
    {
        var w = v;
        /*@m4*/if (v == "a")
        {
            Console.WriteLine("M4 first");
            Unsafe.AsRef(in w.AsSpan()[0]) = 'b';
        }
        if (v == "b")
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static unsafe void M5(string v)
    {
        
        /*@m5*/if (v == "a")
        {
            Console.WriteLine("M5 first");
            Mut(v);
        }
        if (v == "b")
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static unsafe void M6(string v)
    {
        
        /*@m6*/if (v == "a")
        {
            Console.WriteLine("M6 first");
            Mut(other);
        }
        if (v == "b")
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new string[] { new string('a', 1), new string('c', 1) }) M0(x);
        foreach (var x in new string[] { new string('a', 1), new string('c', 1) }) M1(x);
        foreach (var x in new string[] { new string('a', 1), new string('c', 1) }) M2(x);
        foreach (var x in new string[] { new string('a', 1), new string('c', 1) }) M3(x);
        foreach (var x in new string[] { new string('a', 1), new string('c', 1) }) M4(x);
        foreach (var x in new string[] { new string('a', 1), new string('c', 1) }) M5(x);
        foreach (var x in new string[] { new string('a', 1), new string('c', 1) }) M6(x);
    }
}
