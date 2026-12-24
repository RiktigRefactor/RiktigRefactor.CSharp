// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Diagnostics.CodeAnalysis;
struct Auto
{
    public int A, B;
    public Auto(bool c)
    {
        if (c)
        {
            A = 1;
        }
        else
        {
            B = 2;
        }
        /*@a*/Console.WriteLine(A + "," + B);
    }
}
ref struct Holder { public Span<int> S; }
class P
{
    static volatile int vol;
    static int side;
    static int Prop { get { Console.WriteLine("get"); return side++; } set { Console.WriteLine("set " + value); side = value; } }
    static void T(object? s) => Console.WriteLine(s);
    static string Pick<T>(T t) => typeof(T).Name;
    [DoesNotReturn] static void Fail() => throw new InvalidOperationException("fail");
    static void B(bool c, string? s)
    {
        int n;
        if (c)
        {
            n = 1;
            s = "set";
        }
        else
        {
            n = 2;
            if (s == null) Fail();
        }
        /*@b*/T(Pick(s) + s.Length + n);
    }
    static void C(bool c, object? o)
    {
        if (c)
        {
            o ??= "dflt";
        }
        else
        {
            o = o is string str ? str.Length : (object)1.5;
        }
        /*@c*/T(Pick(o) + o.GetHashCode().GetType().Name + (o is IFormattable));
    }
    static void D(bool c)
    {
        Span<int> outer = stackalloc int[2];
        Holder h = new Holder { S = outer.Slice(0, 0) };
        ref int r = ref outer[0];
        if (c)
        {
            r = ref outer[1];
        }
        else
        {
            Span<int> inner = stackalloc int[1];
            inner[0] = 5;
            outer[0] = inner[0];
        }
        /*@d*/h.S = outer;
        r += 10;
        T(h.S[0] + "," + h.S[1]);
    }
    static void E(bool c)
    {
        if (c)
        {
            vol = 1;
        }
        else
        {
            Prop = 5;
        }
        /*@e*/Prop += vol++ + Prop;
        T(side + "," + vol);
    }
    static void F(bool c, out int result, ref int io)
    {
        if (c)
        {
            io = 3;
        }
        else
        {
            result = 0;
            io = 4;
        }
        /*@f*/result = io * 2;
        ref int alias = ref io;
        alias++;
    }
    static void G(bool c)
    {
        try
        {
            if (c)
            {
                side = 100;
            }
            else
            {
                side = 200;
            }
            /*@g*/throw new Exception("at " + side);
        }
        catch (Exception e) when (Log(e)) { T("caught"); }
        finally { T("finally " + side); }
    }
    static bool Log(Exception e) { T("filter " + e.Message + " " + side); return true; }
    static void H(bool c, int? ni)
    {
        if (c)
        {
            ni = null;
        }
        else
        {
            ni ??= 4;
        }
        /*@h*/T(ni?.ToString("D3") ?? default(int?).HasValue.ToString());
    }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            new Auto(c); B(c, "x"); try { B(c, null); } catch (Exception e) { T(e.Message); }
            C(c, null); C(c, "abc"); D(c); E(c);
            int io = 1; F(c, out var res, ref io); T(res + "," + io);
            G(c); H(c, 9); H(c, null);
        }
    }
}
