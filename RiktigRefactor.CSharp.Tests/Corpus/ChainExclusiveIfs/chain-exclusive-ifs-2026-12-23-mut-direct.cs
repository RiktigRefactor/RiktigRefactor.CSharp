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
// ATTACK m21 -
// ATTACK m22 -
// ATTACK m23 -
// ATTACK m24 -
// ATTACK m25 -
// ATTACK m26 -
// ATTACK m27 -
// ATTACK m28 -
// ATTACK m29 -
// ATTACK m30 -
// ATTACK m31 -
// ATTACK m32 -
// ATTACK m33 -
// ATTACK m34 -
// ATTACK m35 -
// ATTACK m36 -
// ATTACK m37 -
// ATTACK m38 -
// ATTACK m39 -
// ATTACK m40 -
// ATTACK m41 -
// ATTACK m42 -
// ATTACK m43 -
// ATTACK m44 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class P
{
    static void Set(out int x) { x = 2; }
    static void Bump(ref int x) { x++; }
    static int Id(int x) => x;
    static void Interlocked(ref int x) { x = 2; }
    class C { public int X; public C() { } public C(out int x) { x = 2; } }
    static void M0(int v)
    {
        
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            v = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(int v)
    {
        
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            v++;
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void M2(int v)
    {
        
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            v += 1;
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static void M3(int v)
    {
        
        /*@m3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
            (v, _) = (2, 3);
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static void M4(int v)
    {
        int w;
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            (w, v) = (3, 2);
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static void M5(int v)
    {
        
        /*@m5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            Set(out v);
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static void M6(int v)
    {
        
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            Bump(ref v);
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void M7(int v)
    {
        
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            Console.WriteLine(v = 2);
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        
    }
    static void M8(int v)
    {
        
        /*@m8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
            var a = new int[5]; a[v = 2] = 1;
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static void M9(int v)
    {
        
        /*@m9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
            for (v = 2; ;) break;
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
        
    }
    static void M10(int v)
    {
        
        /*@m10*/if (v == 1)
        {
            Console.WriteLine("M10 first");
            try { throw new Exception(); } catch when ((v = 2) == 2) { }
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
            _ = 0 switch { 0 => v = 2, _ => 0 };
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
        
    }
    static void M12(int v)
    {
        
        /*@m12*/if (v == 1)
        {
            Console.WriteLine("M12 first");
            var s = $"{v = 2}";
        }
        if (v == 2)
        {
            Console.WriteLine("M12 second");
        }
        
    }
    static void M13(int v)
    {
        
        /*@m13*/if (v == 1)
        {
            Console.WriteLine("M13 first");
            switch (0) { case 0 when (v = 2) == 2: break; }
        }
        if (v == 2)
        {
            Console.WriteLine("M13 second");
        }
        
    }
    static void M14(int v)
    {
        
        /*@m14*/if (v == 1)
        {
            Console.WriteLine("M14 first");
            v <<= 1;
        }
        if (v == 2)
        {
            Console.WriteLine("M14 second");
        }
        
    }
    static void M15(int v)
    {
        
        /*@m15*/if (v == 1)
        {
            Console.WriteLine("M15 first");
            --v; ++v; ++v;
        }
        if (v == 2)
        {
            Console.WriteLine("M15 second");
        }
        
    }
    static void M16(int v)
    {
        
        /*@m16*/if (v == 1)
        {
            Console.WriteLine("M16 first");
            v ^= 3;
        }
        if (v == 2)
        {
            Console.WriteLine("M16 second");
        }
        
    }
    static void M17(int v)
    {
        
        /*@m17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
            checked { v = 2; }
        }
        if (v == 2)
        {
            Console.WriteLine("M17 second");
        }
        
    }
    static void M18(int v)
    {
        
        /*@m18*/if (v == 1)
        {
            Console.WriteLine("M18 first");
            { { v = 2; } }
        }
        if (v == 2)
        {
            Console.WriteLine("M18 second");
        }
        
    }
    static void M19(int v)
    {
        
        /*@m19*/if (v == 1)
        {
            Console.WriteLine("M19 first");
            if (true) v = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M19 second");
        }
        
    }
    static void M20(int v)
    {
        
        /*@m20*/if (v == 1)
        {
            Console.WriteLine("M20 first");
            foreach (var q in new[] { 1 }) v = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M20 second");
        }
        
    }
    static void M21(int v)
    {
        
        /*@m21*/if (v == 1)
        {
            Console.WriteLine("M21 first");
            lock (typeof(P)) v = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M21 second");
        }
        
    }
    static void M22(int v)
    {
        
        /*@m22*/if (v == 1)
        {
            Console.WriteLine("M22 first");
            int.TryParse("2", out v);
        }
        if (v == 2)
        {
            Console.WriteLine("M22 second");
        }
        
    }
    static void M23(int v)
    {
        
        /*@m23*/if (v == 1)
        {
            Console.WriteLine("M23 first");
            new C(out v);
        }
        if (v == 2)
        {
            Console.WriteLine("M23 second");
        }
        
    }
    static void M24(int v)
    {
        
        /*@m24*/if (v == 1)
        {
            Console.WriteLine("M24 first");
            _ = new C { X = v = 2 };
        }
        if (v == 2)
        {
            Console.WriteLine("M24 second");
        }
        
    }
    static void M25(int v)
    {
        
        /*@m25*/if (v == 1)
        {
            Console.WriteLine("M25 first");
            var t = (v = 2, 1);
        }
        if (v == 2)
        {
            Console.WriteLine("M25 second");
        }
        
    }
    static void M26(int v)
    {
        
        /*@m26*/if (v == 1)
        {
            Console.WriteLine("M26 first");
            _ = v == 1 ? v = 2 : 0;
        }
        if (v == 2)
        {
            Console.WriteLine("M26 second");
        }
        
    }
    static void M27(int v)
    {
        
        /*@m27*/if (v == 1)
        {
            Console.WriteLine("M27 first");
            _ = true && (v = 2) == 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M27 second");
        }
        
    }
    static void M28(int v)
    {
        
        /*@m28*/if (v == 1)
        {
            Console.WriteLine("M28 first");
            int[] arr = [v = 2];
        }
        if (v == 2)
        {
            Console.WriteLine("M28 second");
        }
        
    }
    static void M29(int v)
    {
        
        /*@m29*/if (v == 1)
        {
            Console.WriteLine("M29 first");
            var o = new { A = v = 2 };
        }
        if (v == 2)
        {
            Console.WriteLine("M29 second");
        }
        
    }
    static void M30(int v)
    {
        
        /*@m30*/if (v == 1)
        {
            Console.WriteLine("M30 first");
            (v) = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M30 second");
        }
        
    }
    static void M31(int v)
    {
        
        /*@m31*/if (v == 1)
        {
            Console.WriteLine("M31 first");
            (v, var q2) = (2, 3);
        }
        if (v == 2)
        {
            Console.WriteLine("M31 second");
        }
        
    }
    static void M32(int v)
    {
        
        /*@m32*/if (v == 1)
        {
            Console.WriteLine("M32 first");
            (_, (v, _)) = (1, (2, 3));
        }
        if (v == 2)
        {
            Console.WriteLine("M32 second");
        }
        
    }
    static void M33(int v)
    {
        
        /*@m33*/if (v == 1)
        {
            Console.WriteLine("M33 first");
            do v = 2; while (false);
        }
        if (v == 2)
        {
            Console.WriteLine("M33 second");
        }
        
    }
    static void M34(int v)
    {
        
        /*@m34*/if (v == 1)
        {
            Console.WriteLine("M34 first");
            unchecked { v++; }
        }
        if (v == 2)
        {
            Console.WriteLine("M34 second");
        }
        
    }
    static void M35(int v)
    {
        
        /*@m35*/if (v == 1)
        {
            Console.WriteLine("M35 first");
            try { } finally { v = 2; }
        }
        if (v == 2)
        {
            Console.WriteLine("M35 second");
        }
        
    }
    static void M36(int v)
    {
        
        /*@m36*/if (v == 1)
        {
            Console.WriteLine("M36 first");
            using (null) v = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M36 second");
        }
        
    }
    static void M37(int v)
    {
        
        /*@m37*/if (v == 1)
        {
            Console.WriteLine("M37 first");
            Id(v = 2);
        }
        if (v == 2)
        {
            Console.WriteLine("M37 second");
        }
        
    }
    static void M38(int v)
    {
        
        /*@m38*/if (v == 1)
        {
            Console.WriteLine("M38 first");
            ref int r = ref v; r = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M38 second");
        }
        
    }
    static void M39(int v)
    {
        
        /*@m39*/if (v == 1)
        {
            Console.WriteLine("M39 first");
            ref var r = ref Unsafe.AsRef(in v); r = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M39 second");
        }
        
    }
    static void M40(int v)
    {
        
        /*@m40*/if (v == 1)
        {
            Console.WriteLine("M40 first");
            MemoryMarshal.CreateSpan(ref v, 1)[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M40 second");
        }
        
    }
    static void M41(int v)
    {
        
        /*@m41*/if (v == 1)
        {
            Console.WriteLine("M41 first");
            new Span<int>(ref v)[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M41 second");
        }
        
    }
    static void M42(int v)
    {
        
        /*@m42*/if (v == 1)
        {
            Console.WriteLine("M42 first");
            Interlocked(ref v);
        }
        if (v == 2)
        {
            Console.WriteLine("M42 second");
        }
        
    }
    static void M43(int v)
    {
        
        /*@m43*/if (v == 1)
        {
            Console.WriteLine("M43 first");
            System.Threading.Interlocked.Exchange(ref v, 2);
        }
        if (v == 2)
        {
            Console.WriteLine("M43 second");
        }
        
    }
    static void M44(int v)
    {
        
        /*@m44*/if (v == 1)
        {
            Console.WriteLine("M44 first");
            System.Threading.Volatile.Write(ref v, 2);
        }
        if (v == 2)
        {
            Console.WriteLine("M44 second");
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
        foreach (var x in new int[] { 0, 1, 2 }) M21(x);
        foreach (var x in new int[] { 0, 1, 2 }) M22(x);
        foreach (var x in new int[] { 0, 1, 2 }) M23(x);
        foreach (var x in new int[] { 0, 1, 2 }) M24(x);
        foreach (var x in new int[] { 0, 1, 2 }) M25(x);
        foreach (var x in new int[] { 0, 1, 2 }) M26(x);
        foreach (var x in new int[] { 0, 1, 2 }) M27(x);
        foreach (var x in new int[] { 0, 1, 2 }) M28(x);
        foreach (var x in new int[] { 0, 1, 2 }) M29(x);
        foreach (var x in new int[] { 0, 1, 2 }) M30(x);
        foreach (var x in new int[] { 0, 1, 2 }) M31(x);
        foreach (var x in new int[] { 0, 1, 2 }) M32(x);
        foreach (var x in new int[] { 0, 1, 2 }) M33(x);
        foreach (var x in new int[] { 0, 1, 2 }) M34(x);
        foreach (var x in new int[] { 0, 1, 2 }) M35(x);
        foreach (var x in new int[] { 0, 1, 2 }) M36(x);
        foreach (var x in new int[] { 0, 1, 2 }) M37(x);
        foreach (var x in new int[] { 0, 1, 2 }) M38(x);
        foreach (var x in new int[] { 0, 1, 2 }) M39(x);
        foreach (var x in new int[] { 0, 1, 2 }) M40(x);
        foreach (var x in new int[] { 0, 1, 2 }) M41(x);
        foreach (var x in new int[] { 0, 1, 2 }) M42(x);
        foreach (var x in new int[] { 0, 1, 2 }) M43(x);
        foreach (var x in new int[] { 0, 1, 2 }) M44(x);
    }
}
