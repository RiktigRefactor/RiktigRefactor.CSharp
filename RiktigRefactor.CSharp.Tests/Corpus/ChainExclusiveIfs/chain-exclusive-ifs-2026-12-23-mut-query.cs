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
// ATTACK m12 -
// ATTACK m13 -
// ATTACK m14 -
// ATTACK m15 -
// ATTACK m16 -
// ATTACK m17 -
// ATTACK m18 -
// ATTACK m19 -
// ATTACK m20 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Collections.Generic;
class P
{
    static int Set(out int x) { x = 2; return 0; }
    static int Bump(ref int x) { x++; return 0; }
    static void M0(int v)
    {
        var q = from x in new[] { 2 } where (v = x) == 2 select x;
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
        var q = from x in new[] { 2 } let y = v = x select y;
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void M2(int v)
    {
        var q = from x in new[] { 2 } orderby (v = x) select x;
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static void M3(int v)
    {
        var q = from x in new[] { 2 } group x by v = x;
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
        var q = from x in new[] { 2 } group v = x by x;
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
        var q = from x in new[] { 2 } join y in new[] { 2 } on (v = x) equals y select x;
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
        var q = from x in new[] { 2 } join y in new[] { 2 } on x equals (v = y) select x;
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void M7(int v)
    {
        var q = from x in new[] { 2 } from y in new[] { v = x } select y;
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        
    }
    static void M8(int v)
    {
        var q = from x in new[] { 2 } select v++;
        /*@m8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static void M9(int v)
    {
        var q = from x in new[] { 2 } select Set(out v);
        /*@m9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
        
    }
    static void M10(int v)
    {
        var q = from x in new[] { 2 } select Bump(ref v);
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
        
        /*@m11*/if (v == 1)
        {
            Console.WriteLine("M11 first");
            foreach (var z in from x in new[] { 2 } select v = x) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
        
    }
    static void M12(int v)
    {
        var q = from x in new[] { 2 } select x into y select v = y;
        /*@m12*/if (v == 1)
        {
            Console.WriteLine("M12 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M12 second");
        }
        
    }
    static void M13(int v)
    {
        var q = from x in new[] { 2 } join y in new[] { 2 } on x equals y into g select v = x;
        /*@m13*/if (v == 1)
        {
            Console.WriteLine("M13 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M13 second");
        }
        
    }
    static void M14(int v)
    {
        var q = from x in new[] { 2 } let f = (Action)(() => v = 2) select f;
        /*@m14*/if (v == 1)
        {
            Console.WriteLine("M14 first");
            foreach (var z in q) z();
        }
        if (v == 2)
        {
            Console.WriteLine("M14 second");
        }
        
    }
    static void M15(int v)
    {
        var q = from x in new[] { 2 } select v;
        /*@m15*/if (v == 1)
        {
            Console.WriteLine("M15 first");
            foreach (var z in q) Console.WriteLine(z);
        }
        if (v == 2)
        {
            Console.WriteLine("M15 second");
        }
        
    }
    static void M16(int v)
    {
        var q = from x in new[] { 2 } from y in new[] { 3 } select v = x;
        /*@m16*/if (v == 1)
        {
            Console.WriteLine("M16 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M16 second");
        }
        
    }
    static void M17(int v)
    {
        var q = from x in new[] { 2 } orderby x, (v = x) descending select x;
        /*@m17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M17 second");
        }
        
    }
    static void M18(int v)
    {
        var q = from x in new[] { 2 } select (v, _) = (x, 1);
        /*@m18*/if (v == 1)
        {
            Console.WriteLine("M18 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M18 second");
        }
        
    }
    static void M19(int v)
    {
        IEnumerable<int> q = from int x in new object[] { 2 } select v = x;
        /*@m19*/if (v == 1)
        {
            Console.WriteLine("M19 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M19 second");
        }
        
    }
    static void M20(int v)
    {
        var q = from x in new[] { v = 2 } select x;
        /*@m20*/if (v == 1)
        {
            Console.WriteLine("M20 first");
            
        }
        if (v == 2)
        {
            Console.WriteLine("M20 second");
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
        foreach (var x in new int[] { 0, 1, 2 }) M12(x);
        foreach (var x in new int[] { 0, 1, 2 }) M13(x);
        foreach (var x in new int[] { 0, 1, 2 }) M14(x);
        foreach (var x in new int[] { 0, 1, 2 }) M15(x);
        foreach (var x in new int[] { 0, 1, 2 }) M16(x);
        foreach (var x in new int[] { 0, 1, 2 }) M17(x);
        foreach (var x in new int[] { 0, 1, 2 }) M18(x);
        foreach (var x in new int[] { 0, 1, 2 }) M19(x);
        foreach (var x in new int[] { 0, 1, 2 }) M20(x);
    }
}
