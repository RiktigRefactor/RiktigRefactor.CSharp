// ATTACK m0 -
// ATTACK m1 -
// ATTACK m2 -
// ATTACK m3 -
// ATTACK m4 -
// ATTACK m5 -
// ATTACK m6 -
// ATTACK m7 -
// ATTACK m8 -
// ATTACK m9 -
// ATTACK m10 -
// ATTACK m11 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Collections.Generic;
class P
{
    static void M0(int v)
    {
        var q = from x in new[] { 2 } select int.TryParse("2", out v);
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(int v)
    {
        var q = from x in new[] { 2 } select Lf();
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        int Lf() => 0;
    }
    static void M2(int v)
    {
        var q = from x in new[] { 2 } where x == v select x;
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            foreach (var z in q) Console.WriteLine(z);
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static void M3(int v)
    {
        IEnumerable<int> q = new[] { 2 }; q = from x in q select v += 1;
        /*@m3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static void M4(int v)
    {
        var q = from x in new[] { 2 } select new { A = v = x };
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static void M5(int v)
    {
        var q = new[] { 2 }.Select(x => x).Where(x => (v = x) == 2);
        /*@m5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static void M6(int v)
    {
        var q = (from x in new[] { 2 } select v = x).ToList();
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void M7(int v)
    {
        var q = from x in new[] { 2 } select x;
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        q = from x in q select v = x;
    }
    static void M8(int v)
    {
        Func<IEnumerable<int>> f = () => from x in new[] { 2 } select v = x;
        /*@m8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
            foreach (var z in f()) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static void M9(int v)
    {
        var q = from x in new[] { 2 } select (Func<int>)(() => v = x);
        /*@m9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
            foreach (var z in q) z();
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
        
    }
    static void M10(int v)
    {
        var q = from x in new[] { 2 } select ++v;
        /*@m10*/if (v == 1)
        {
            Console.WriteLine("M10 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M10 second");
        }
        
    }
    static void M11(int v)
    {
        var q = from x in new[] { 3 } select v ^= x;
        /*@m11*/if (v == 1)
        {
            Console.WriteLine("M11 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new int[] { 0, 1, 2 }) M0(x);
        foreach (var x in new int[] { 0, 1, 2 }) M1(x);
        foreach (var x in new int[] { 0, 1, 2 }) M2(x);
        foreach (var x in new int[] { 0, 1, 2 }) M3(x);
        foreach (var x in new int[] { 0, 1, 2 }) M4(x);
        foreach (var x in new int[] { 0, 1, 2 }) M5(x);
        foreach (var x in new int[] { 0, 1, 2 }) M6(x);
        foreach (var x in new int[] { 0, 1, 2 }) M7(x);
        foreach (var x in new int[] { 0, 1, 2 }) M8(x);
        foreach (var x in new int[] { 0, 1, 2 }) M9(x);
        foreach (var x in new int[] { 0, 1, 2 }) M10(x);
        foreach (var x in new int[] { 0, 1, 2 }) M11(x);
    }
}
