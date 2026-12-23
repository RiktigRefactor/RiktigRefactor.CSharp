// ATTACK m0 -
// ATTACK m1 -
// ATTACK m2 -
// ATTACK m3 -
// ATTACK m4 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
[InterpolatedStringHandler]
ref struct Hnd
{
    public Hnd(int a, int b) { }
    public Hnd(int a, int b, in int r) { Unsafe.AsRef(in r) = 2; }
    public void AppendLiteral(string s) { }
    public void AppendFormatted(in int x) { Unsafe.AsRef(in x) = 2; }
}
[InterpolatedStringHandler]
class HndC
{
    public HndC(int a, int b) { }
    public void AppendLiteral(string s) { }
    public void AppendFormatted(in int x) { Unsafe.AsRef(in x) = 2; }
}
class P
{
    static void Take(Hnd h) { }
    static void TakeC(HndC h) { }
    static void TakeArg(int r, [InterpolatedStringHandlerArgument("r")] Hnd h) { }
    static void TakeArgIn(in int r, [InterpolatedStringHandlerArgument("r")] Hnd h) { }
    static void M0(int v)
    {
        
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            Take($"{v}");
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
            TakeC($"{v}");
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
            HndC h = $"a{v}";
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
            TakeArg(v, $"x");
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static void M4(int v)
    {
        
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            TakeArgIn(in v, $"x");
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new int[] { 0, 1, 2 }) M0(x);
        foreach (var x in new int[] { 0, 1, 2 }) M1(x);
        foreach (var x in new int[] { 0, 1, 2 }) M2(x);
        foreach (var x in new int[] { 0, 1, 2 }) M3(x);
        foreach (var x in new int[] { 0, 1, 2 }) M4(x);
    }
}
