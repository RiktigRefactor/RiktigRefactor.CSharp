// ATTACK a0_0 -
// ATTACK a0_1 -
// ATTACK a1_0 -
// ATTACK a1_1 -
// ATTACK a2_0 -
// ATTACK a2_1 -
// ATTACK a3_0 -
// ATTACK a3_1 -
// ATTACK a4_0 -
// ATTACK a4_1 -
// ATTACK a5_0 -
// ATTACK a5_1 -
// ATTACK a6_0 -
// ATTACK a6_1 -
// ATTACK a7_0 -
// ATTACK a7_1 -
// ATTACK a8_0 -
// ATTACK a8_1 -
// ATTACK a9_0 -
// ATTACK a9_1 -
// ATTACK a10_0 -
// ATTACK a10_1 -
// ATTACK a11_0 -
// ATTACK a11_1 -
// ATTACK a12_0 -
// ATTACK a12_1 -
// ATTACK a13_0 -
// ATTACK a13_1 -
// ATTACK a14_0 -
// ATTACK a14_1 -
// ATTACK a15_0 -
// ATTACK a15_1 -
// ATTACK a16_0 -
// ATTACK a16_1 -
// ATTACK a17_0 -
// ATTACK a17_1 -
// ATTACK a18_0 -
// ATTACK a18_1 -
// ATTACK a19_0 -
// ATTACK a19_1 -
// ATTACK a20_0 -
// ATTACK a20_1 -
// ATTACK a21_0 -
// ATTACK a21_1 -
// ATTACK a22_0 -
// ATTACK a22_1 -
// ATTACK a23_0 -
// ATTACK a23_1 -
// ATTACK a24_0 -
// ATTACK a24_1 -
// ATTACK a26_0 -
// ATTACK a26_1 -
// ATTACK a27_0 -
// ATTACK a27_1 -
// ATTACK a28_0 -
// ATTACK a28_1 -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class D : IDisposable { public D() { P.sf += 10; } public void Dispose() { P.sf += 100; } }
class AD : IAsyncDisposable { public AD() { P.sf += 10; } public ValueTask DisposeAsync() { P.sf += 100; return default; } }
class P
{
    public static int sf = 1;
    static object obj = new object();
    static int[] arr = { 1 };
    static int Bump() => ++sf;
    static D Make() => new D();
    static object Lk() { sf += 10; return obj; }
    static bool Cond() { sf += 10; return true; }
    static int[] Arr() { sf += 10; return new int[1]; }
    static IEnumerable<int> Seq() { sf += 10; yield return 1; }
    static int T0_0()
    {
        var /*@a0_0*/v = Bump();
        using (new D())
        {
            return v + sf;
        }
    }
    static int T0_1()
    {
        var /*@a0_1*/v = sf;
        using (new D())
        {
            return v + sf;
        }
    }
    static int T1_0()
    {
        var /*@a1_0*/v = Bump();
        using (var d = new D())
        {
            return v + sf;
        }
    }
    static int T1_1()
    {
        var /*@a1_1*/v = sf;
        using (var d = new D())
        {
            return v + sf;
        }
    }
    static int T2_0()
    {
        var /*@a2_0*/v = Bump();
        using (D d = Make(), e = Make())
        {
            return v + sf;
        }
    }
    static int T2_1()
    {
        var /*@a2_1*/v = sf;
        using (D d = Make(), e = Make())
        {
            return v + sf;
        }
    }
    static int T3_0()
    {
        var /*@a3_0*/v = Bump();
        using (Make())
            return v + sf;
    }
    static int T3_1()
    {
        var /*@a3_1*/v = sf;
        using (Make())
            return v + sf;
    }
    static int T4_0()
    {
        var /*@a4_0*/v = Bump();
        lock (Lk())
        {
            return v + sf;
        }
    }
    static int T4_1()
    {
        var /*@a4_1*/v = sf;
        lock (Lk())
        {
            return v + sf;
        }
    }
    static int T5_0()
    {
        var /*@a5_0*/v = Bump();
        if (Cond())
        {
            return v + sf;
        }
        return -1;
    }
    static int T5_1()
    {
        var /*@a5_1*/v = sf;
        if (Cond())
        {
            return v + sf;
        }
        return -1;
    }
    static int T6_0()
    {
        var /*@a6_0*/v = Bump();
        if (Cond())
            return v + sf;
        return -1;
    }
    static int T6_1()
    {
        var /*@a6_1*/v = sf;
        if (Cond())
            return v + sf;
        return -1;
    }
    static int T7_0()
    {
        var /*@a7_0*/v = Bump();
        if (sf > 0)
        {
            return v + sf;
        }
        return -1;
    }
    static int T7_1()
    {
        var /*@a7_1*/v = sf;
        if (sf > 0)
        {
            return v + sf;
        }
        return -1;
    }
    static int T8_0()
    {
        var /*@a8_0*/v = Bump();
        while (Cond())
        {
            return v + sf;
        }
        return -1;
    }
    static int T8_1()
    {
        var /*@a8_1*/v = sf;
        while (Cond())
        {
            return v + sf;
        }
        return -1;
    }
    static int T9_0()
    {
        var /*@a9_0*/v = Bump();
        switch (Bump())
        {
            default:
                return v + sf;
        }
    }
    static int T9_1()
    {
        var /*@a9_1*/v = sf;
        switch (Bump())
        {
            default:
                return v + sf;
        }
    }
    static int T10_0()
    {
        var /*@a10_0*/v = Bump();
        foreach (var q in Seq())
        {
            return v + sf;
        }
        return -1;
    }
    static int T10_1()
    {
        var /*@a10_1*/v = sf;
        foreach (var q in Seq())
        {
            return v + sf;
        }
        return -1;
    }
    static int T11_0()
    {
        var /*@a11_0*/v = Bump();
        for (int i = Bump(); ; )
        {
            return v + sf;
        }
    }
    static int T11_1()
    {
        var /*@a11_1*/v = sf;
        for (int i = Bump(); ; )
        {
            return v + sf;
        }
    }
    static int T12_0()
    {
        var /*@a12_0*/v = Bump();
        if (Arr() != null)
        {
            return v + sf;
        }
        return -1;
    }
    static int T12_1()
    {
        var /*@a12_1*/v = sf;
        if (Arr() != null)
        {
            return v + sf;
        }
        return -1;
    }
    static int T13_0()
    {
        var /*@a13_0*/v = Bump();
        try
        {
            return v + sf;
        }
        finally
        {
            sf = 0;
        }
    }
    static int T13_1()
    {
        var /*@a13_1*/v = sf;
        try
        {
            return v + sf;
        }
        finally
        {
            sf = 0;
        }
    }
    static int T14_0()
    {
        var /*@a14_0*/v = Bump();
        checked
        {
            return v + sf;
        }
    }
    static int T14_1()
    {
        var /*@a14_1*/v = sf;
        checked
        {
            return v + sf;
        }
    }
    static int T15_0()
    {
        var /*@a15_0*/v = Bump();
        {
            return v + sf;
        }
    }
    static int T15_1()
    {
        var /*@a15_1*/v = sf;
        {
            return v + sf;
        }
    }
    static int T16_0()
    {
        var /*@a16_0*/v = Bump();
        do
        {
            return v + sf;
        }
        while (Cond());
    }
    static int T16_1()
    {
        var /*@a16_1*/v = sf;
        do
        {
            return v + sf;
        }
        while (Cond());
    }
    static int T17_0()
    {
        var /*@a17_0*/v = Bump();
        using var d = new D();
        return v + sf;
    }
    static int T17_1()
    {
        var /*@a17_1*/v = sf;
        using var d = new D();
        return v + sf;
    }
    static async Task<int> T18_0()
    {
        var /*@a18_0*/v = Bump();
        await using (new AD())
        {
            return v + sf;
        }
    }
    static async Task<int> T18_1()
    {
        var /*@a18_1*/v = sf;
        await using (new AD())
        {
            return v + sf;
        }
    }
    static int T19_0()
    {
        var /*@a19_0*/v = Bump();
        foreach (var q in new[] { 1 })
        {
            return v + sf;
        }
        return -1;
    }
    static int T19_1()
    {
        var /*@a19_1*/v = sf;
        foreach (var q in new[] { 1 })
        {
            return v + sf;
        }
        return -1;
    }
    static int T20_0()
    {
        var /*@a20_0*/v = Bump();
        if (Cond()) { }
        else
        {
            return v + sf;
        }
        return -1;
    }
    static int T20_1()
    {
        var /*@a20_1*/v = sf;
        if (Cond()) { }
        else
        {
            return v + sf;
        }
        return -1;
    }
    static int T21_0()
    {
        var /*@a21_0*/v = Bump();
        switch (sf)
        {
            case var z when Cond():
                return v + sf;
        }
        return -1;
    }
    static int T21_1()
    {
        var /*@a21_1*/v = sf;
        switch (sf)
        {
            case var z when Cond():
                return v + sf;
        }
        return -1;
    }
    static int T22_0()
    {
        var /*@a22_0*/v = Bump();
        return Cond() ? v + sf : -1;
    }
    static int T22_1()
    {
        var /*@a22_1*/v = sf;
        return Cond() ? v + sf : -1;
    }
    static int T23_0()
    {
        var /*@a23_0*/v = Bump();
        return sf switch { var z when Cond() => v + sf, _ => -1 };
    }
    static int T23_1()
    {
        var /*@a23_1*/v = sf;
        return sf switch { var z when Cond() => v + sf, _ => -1 };
    }
    static int T24_0()
    {
        var /*@a24_0*/v = Bump();
        L: if (Cond())
        {
            return v + sf;
        }
        return -1;
    }
    static int T24_1()
    {
        var /*@a24_1*/v = sf;
        L: if (Cond())
        {
            return v + sf;
        }
        return -1;
    }
    static int T26_0()
    {
        var /*@a26_0*/v = Bump();
        lock (obj)
        {
            return v + sf;
        }
    }
    static int T26_1()
    {
        var /*@a26_1*/v = sf;
        lock (obj)
        {
            return v + sf;
        }
    }
    static int T27_0()
    {
        var /*@a27_0*/v = Bump();
        using (null)
        {
            return v + sf;
        }
    }
    static int T27_1()
    {
        var /*@a27_1*/v = sf;
        using (null)
        {
            return v + sf;
        }
    }
    static int T28_0()
    {
        var /*@a28_0*/v = Bump();
        foreach (var q in arr)
        {
            return v + sf;
        }
        return -1;
    }
    static int T28_1()
    {
        var /*@a28_1*/v = sf;
        foreach (var q in arr)
        {
            return v + sf;
        }
        return -1;
    }
    static void Main()
    {
        sf = 1; Console.WriteLine("0_0 " + T0_0() + " " + sf);
        sf = 1; Console.WriteLine("0_1 " + T0_1() + " " + sf);
        sf = 1; Console.WriteLine("1_0 " + T1_0() + " " + sf);
        sf = 1; Console.WriteLine("1_1 " + T1_1() + " " + sf);
        sf = 1; Console.WriteLine("2_0 " + T2_0() + " " + sf);
        sf = 1; Console.WriteLine("2_1 " + T2_1() + " " + sf);
        sf = 1; Console.WriteLine("3_0 " + T3_0() + " " + sf);
        sf = 1; Console.WriteLine("3_1 " + T3_1() + " " + sf);
        sf = 1; Console.WriteLine("4_0 " + T4_0() + " " + sf);
        sf = 1; Console.WriteLine("4_1 " + T4_1() + " " + sf);
        sf = 1; Console.WriteLine("5_0 " + T5_0() + " " + sf);
        sf = 1; Console.WriteLine("5_1 " + T5_1() + " " + sf);
        sf = 1; Console.WriteLine("6_0 " + T6_0() + " " + sf);
        sf = 1; Console.WriteLine("6_1 " + T6_1() + " " + sf);
        sf = 1; Console.WriteLine("7_0 " + T7_0() + " " + sf);
        sf = 1; Console.WriteLine("7_1 " + T7_1() + " " + sf);
        sf = 1; Console.WriteLine("8_0 " + T8_0() + " " + sf);
        sf = 1; Console.WriteLine("8_1 " + T8_1() + " " + sf);
        sf = 1; Console.WriteLine("9_0 " + T9_0() + " " + sf);
        sf = 1; Console.WriteLine("9_1 " + T9_1() + " " + sf);
        sf = 1; Console.WriteLine("10_0 " + T10_0() + " " + sf);
        sf = 1; Console.WriteLine("10_1 " + T10_1() + " " + sf);
        sf = 1; Console.WriteLine("11_0 " + T11_0() + " " + sf);
        sf = 1; Console.WriteLine("11_1 " + T11_1() + " " + sf);
        sf = 1; Console.WriteLine("12_0 " + T12_0() + " " + sf);
        sf = 1; Console.WriteLine("12_1 " + T12_1() + " " + sf);
        sf = 1; Console.WriteLine("13_0 " + T13_0() + " " + sf);
        sf = 1; Console.WriteLine("13_1 " + T13_1() + " " + sf);
        sf = 1; Console.WriteLine("14_0 " + T14_0() + " " + sf);
        sf = 1; Console.WriteLine("14_1 " + T14_1() + " " + sf);
        sf = 1; Console.WriteLine("15_0 " + T15_0() + " " + sf);
        sf = 1; Console.WriteLine("15_1 " + T15_1() + " " + sf);
        sf = 1; Console.WriteLine("16_0 " + T16_0() + " " + sf);
        sf = 1; Console.WriteLine("16_1 " + T16_1() + " " + sf);
        sf = 1; Console.WriteLine("17_0 " + T17_0() + " " + sf);
        sf = 1; Console.WriteLine("17_1 " + T17_1() + " " + sf);
        sf = 1; Console.WriteLine("18_0 " + T18_0().Result + " " + sf);
        sf = 1; Console.WriteLine("18_1 " + T18_1().Result + " " + sf);
        sf = 1; Console.WriteLine("19_0 " + T19_0() + " " + sf);
        sf = 1; Console.WriteLine("19_1 " + T19_1() + " " + sf);
        sf = 1; Console.WriteLine("20_0 " + T20_0() + " " + sf);
        sf = 1; Console.WriteLine("20_1 " + T20_1() + " " + sf);
        sf = 1; Console.WriteLine("21_0 " + T21_0() + " " + sf);
        sf = 1; Console.WriteLine("21_1 " + T21_1() + " " + sf);
        sf = 1; Console.WriteLine("22_0 " + T22_0() + " " + sf);
        sf = 1; Console.WriteLine("22_1 " + T22_1() + " " + sf);
        sf = 1; Console.WriteLine("23_0 " + T23_0() + " " + sf);
        sf = 1; Console.WriteLine("23_1 " + T23_1() + " " + sf);
        sf = 1; Console.WriteLine("24_0 " + T24_0() + " " + sf);
        sf = 1; Console.WriteLine("24_1 " + T24_1() + " " + sf);
        sf = 1; Console.WriteLine("26_0 " + T26_0() + " " + sf);
        sf = 1; Console.WriteLine("26_1 " + T26_1() + " " + sf);
        sf = 1; Console.WriteLine("27_0 " + T27_0() + " " + sf);
        sf = 1; Console.WriteLine("27_1 " + T27_1() + " " + sf);
        sf = 1; Console.WriteLine("28_0 " + T28_0() + " " + sf);
        sf = 1; Console.WriteLine("28_1 " + T28_1() + " " + sf);
    }
}
