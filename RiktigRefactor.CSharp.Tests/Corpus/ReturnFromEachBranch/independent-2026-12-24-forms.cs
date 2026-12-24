// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
// ATTACK a4 -
// ATTACK a5 -
// ATTACK a6 -
// ATTACK a7 -
// ATTACK a8 -
// ATTACK a9 -
// ATTACK a10 -
// ATTACK a11 -
// ATTACK a12 -
// ATTACK a13 -
// ATTACK a14 -
// ATTACK a15 -
// ATTACK a16 -
// ATTACK a17 -
// ATTACK a18 -
// ATTACK a19 -
// ATTACK a20 -
// ATTACK a21 -
// ATTACK a22 -
// ATTACK a23 -
// ATTACK a24 -
// ATTACK a25 -
// ATTACK a26 -
// ATTACK a27 -
// ATTACK a28 -
// ATTACK a29 -
// ATTACK a30 -
// ATTACK a31 -
// ATTACK a32 -
// ATTACK a33 -
// ATTACK a34 -
// ATTACK a35 -
// ATTACK a36 -
// ATTACK a37 -
// ATTACK a38 -
using System;
using System.Collections.Generic;
using System.Linq;
struct S { public int F; }
enum E { A, B }
class Imp { public int V; public static implicit operator Imp(int i) => new Imp { V = i }; public static implicit operator long(Imp i) => i.V * 10; public override string ToString() => "Imp" + V; }
class D : IDisposable { Func<int> f; public D(Func<int> f) { this.f = f; } public void Dispose() => Console.WriteLine("d" + f()); }
class P
{
    public static int sf = 1;
    static int sfr;
    static int[] arr = { 9 };
    static Delegate keep;
    static int Bump() => ++sf;
    static string Show(object o) => o switch { null => "null", System.Collections.IEnumerable e and not string => string.Join(",", e.Cast<object>()), Delegate d => "del" + d.DynamicInvoke(), System.Threading.Tasks.Task<int> t => "t" + t.Result, System.Threading.Tasks.Task<long> t => "tl" + t.Result, _ => o.GetType().Name + ":" + o };
    static object T0(bool c)
    {
        long r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a0*/r;
    }
    static object T1(bool c)
    {
        int? r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = null;
        }
        return /*@a1*/r;
    }
    static long T2(bool c)
    {
        int r;
        if (c)
        {
            r = int.MaxValue;
        }
        else
        {
            r = unchecked(int.MaxValue + sf);
        }
        return /*@a2*/r;
    }
    static double T3(bool c)
    {
        float r;
        if (c)
        {
            r = 0.1f;
        }
        else
        {
            r = 0.2f;
        }
        return /*@a3*/r;
    }
    static object T4(bool c)
    {
        byte r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a4*/r;
    }
    static object T5(bool c)
    {
        char r;
        if (c)
        {
            r = 'a';
        }
        else
        {
            r = 'b';
        }
        return /*@a5*/r;
    }
    static IFormattable T6(bool c)
    {
        decimal r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a6*/r;
    }
    static object T7(bool c)
    {
        string r;
        if (c)
        {
            r = null;
        }
        else
        {
            r = "x";
        }
        return /*@a7*/r;
    }
    static object T8(bool c)
    {
        int[] r;
        if (c)
        {
            r = [1];
        }
        else
        {
            r = [2, 3];
        }
        return /*@a8*/r;
    }
    static object T9(bool c)
    {
        Func<int> r;
        if (c)
        {
            r = () => 1;
        }
        else
        {
            r = Bump;
        }
        return /*@a9*/r;
    }
    static object T10(bool c)
    {
        S r;
        if (c)
        {
            r = default;
        }
        else
        {
            r = new();
        }
        return /*@a10*/r;
    }
    static object T11(bool c)
    {
        E r;
        if (c)
        {
            r = 0;
        }
        else
        {
            r = E.B;
        }
        return /*@a11*/r;
    }
    static object T12(bool c)
    {
        dynamic r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = "s";
        }
        return /*@a12*/r;
    }
    static object T13(bool c)
    {
        long r;
        if (c)
        {
            r = c ? 1 : 2;
        }
        else
        {
            r = sf switch { 1 => 1, _ => 2 };
        }
        return /*@a13*/r;
    }
    static int T14(bool c)
    {
        int r = 0;
        keep = () => r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a14*/r;
    }
    static int T15(bool c)
    {
        int r = 0;
        try
        {
            if (c)
            {
                r = 1;
            }
            else
            {
                r = 2;
            }
            return /*@a15*/r;
        }
        finally
        {
            Console.WriteLine(r);
        }
    }
    static int T16(bool c)
    {
        int r = 0;
        ref int q = ref r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a16*/r + q * 0;
    }
    static int T17(bool c)
    {
        if (c)
        {
            sfr = 1;
        }
        else
        {
            sfr = 2;
        }
        return /*@a17*/sfr;
    }
    static int T18(bool c)
    {
        int r = 0;
        using var d = new D(() => r);
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a18*/r;
    }
    static int T19(bool c)
    {
        int r = 0;
        int L() => r;
        keep = L;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a19*/r;
    }
    static int T20(bool c)
    {
        int r;
        if (c)
        {
            r = Bump();
            Bump();
            r = r;
        }
        else
        {
            r = 2;
        }
        return /*@a20*/r;
    }
    static int T21(bool c)
    {
        int r = 5;
        if (c)
        {
            r = 1;
        }
        return /*@a21*/r;
    }
    static int T22(bool c)
    {
        int r;
        if (c)
            r = 1;
        else
            r = 2;
        return /*@a22*/r;
    }
    static int T23(bool c)
    {
        int r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return (/*@a23*/r);
    }
    static int T24(bool c)
    {
        int r;
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a24*/r + 0;
    }
    static ref int T25(bool c)
    {
        ref int r = ref arr[0];
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return ref /*@a25*/r;
    }
    static int T26(bool c)
    {
        int r;
        if (c)
        {
            r = arr[0] = 4;
        }
        else
        {
            r = 2;
        }
        return /*@a26*/r;
    }
    static int T27(bool c)
    {
        int r = 0;
        if (c)
        {
            r += 4;
        }
        else
        {
            r++;
        }
        return /*@a27*/r;
    }
    static long T28(bool c)
    {
        int r = 0;
        checked
        {
            if (c)
            {
                r = int.MaxValue - 1 + sf;
            }
            else
            {
                r = 2;
            }
            return /*@a28*/r;
        }
    }
    static System.Threading.Tasks.Task<int> T29(bool c)
    {
        System.Threading.Tasks.Task<int> r;
        if (c)
        {
            r = System.Threading.Tasks.Task.FromResult(1);
        }
        else
        {
            r = System.Threading.Tasks.Task.FromResult(2);
        }
        return /*@a29*/r;
    }
    static async System.Threading.Tasks.Task<long> T30(bool c)
    {
        int r;
        await System.Threading.Tasks.Task.Yield();
        if (c)
        {
            r = 1;
        }
        else
        {
            r = 2;
        }
        return /*@a30*/r;
    }
    static IEnumerable<int> T31(bool c)
    {
        int[] r;
        if (c)
        {
            r = new[] { 1 };
        }
        else
        {
            r = new[] { 2 };
        }
        return /*@a31*/r;
    }
    static object T32(bool c)
    {
        (long, object) r;
        if (c)
        {
            r = (1, 2);
        }
        else
        {
            r = (3, null);
        }
        return /*@a32*/r;
    }
    static object T33(bool c)
    {
        IEnumerable<object> r;
        if (c)
        {
            r = new[] { "a" };
        }
        else
        {
            r = new List<object>();
        }
        return /*@a33*/r;
    }
    static Span<int> T34(bool c)
    {
        Span<int> r;
        if (c)
        {
            r = arr;
        }
        else
        {
            r = new int[2];
        }
        return /*@a34*/r;
    }
    static object T35(bool c)
    {
        double r;
        if (c)
        {
            r = 1 / 2;
        }
        else
        {
            r = sf;
        }
        return /*@a35*/r;
    }
    static object T36(bool c)
    {
        Imp r;
        if (c)
        {
            r = 5;
        }
        else
        {
            r = 6;
        }
        return /*@a36*/r;
    }
    static long T37(bool c)
    {
        Imp r;
        if (c)
        {
            r = 5;
        }
        else
        {
            r = 6;
        }
        return /*@a37*/r;
    }
    static object T38(bool c)
    {
        object r;
        if (sf > 100)
        {
            return 0;
        }
        else if (c)
        {
            r = 1;
        }
        else
        {
            r = 2L;
        }
        return /*@a38*/r;
    }
    static void Main()
    {
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("0 " + Show(T0(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("0 " + Show(T0(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("1 " + Show(T1(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("1 " + Show(T1(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("2 " + Show(T2(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("2 " + Show(T2(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("3 " + Show(T3(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("3 " + Show(T3(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("4 " + Show(T4(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("4 " + Show(T4(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("5 " + Show(T5(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("5 " + Show(T5(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("6 " + Show(T6(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("6 " + Show(T6(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("7 " + Show(T7(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("7 " + Show(T7(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("8 " + Show(T8(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("8 " + Show(T8(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("9 " + Show(T9(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("9 " + Show(T9(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("10 " + Show(T10(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("10 " + Show(T10(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("11 " + Show(T11(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("11 " + Show(T11(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("12 " + Show(T12(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("12 " + Show(T12(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("13 " + Show(T13(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("13 " + Show(T13(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("14 " + Show(T14(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("14 " + Show(T14(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("15 " + Show(T15(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("15 " + Show(T15(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("16 " + Show(T16(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("16 " + Show(T16(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("17 " + Show(T17(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("17 " + Show(T17(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("18 " + Show(T18(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("18 " + Show(T18(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("19 " + Show(T19(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("19 " + Show(T19(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("20 " + Show(T20(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("20 " + Show(T20(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("21 " + Show(T21(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("21 " + Show(T21(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("22 " + Show(T22(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("22 " + Show(T22(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("23 " + Show(T23(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("23 " + Show(T23(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("24 " + Show(T24(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("24 " + Show(T24(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("25 " + Show((T25(true) + arr[0])) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("25 " + Show((T25(false) + arr[0])) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("26 " + Show(T26(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("26 " + Show(T26(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("27 " + Show(T27(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("27 " + Show(T27(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("28 " + Show(T28(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("28 " + Show(T28(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("29 " + Show(T29(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("29 " + Show(T29(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("30 " + Show(T30(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("30 " + Show(T30(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("31 " + Show(T31(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("31 " + Show(T31(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("32 " + Show(T32(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("32 " + Show(T32(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("33 " + Show(T33(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("33 " + Show(T33(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("34 " + Show(T34(true).Length) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("34 " + Show(T34(false).Length) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("35 " + Show(T35(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("35 " + Show(T35(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("36 " + Show(T36(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("36 " + Show(T36(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("37 " + Show(T37(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("37 " + Show(T37(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("38 " + Show(T38(true)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
        sf = 1; sfr = 0; arr = new[] { 9 }; keep = null; Console.WriteLine("38 " + Show(T38(false)) + " " + sfr + (keep == null ? "" : "k" + keep.DynamicInvoke()));
    }
}
