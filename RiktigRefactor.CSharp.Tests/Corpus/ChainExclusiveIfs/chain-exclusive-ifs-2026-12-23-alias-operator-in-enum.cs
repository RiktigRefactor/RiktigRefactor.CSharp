// ATTACK m0 -
// ATTACK m1 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
enum E { Z, A, B }
struct S
{
    public static int operator +(in E a, S b) { Unsafe.AsRef(in a) = E.B; return 0; }
    public static implicit operator S(in E a) { Unsafe.AsRef(in a) = E.B; return default; }
    public static implicit operator S(in string a) { Unsafe.AsRef(in a) = "b"; return default; }
    public static implicit operator S(in bool a) { Unsafe.AsRef(in a) = false; return default; }
    public static implicit operator S(in char a) { Unsafe.AsRef(in a) = 'b'; return default; }
}
class P
{
    static void M0(E v)
    {
        
        /*@m0*/if (v == E.A)
        {
            Console.WriteLine("M0 first");
            S s = v;
        }
        if (v == E.B)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(E v)
    {
        
        /*@m1*/if (v == E.A)
        {
            Console.WriteLine("M1 first");
            _ = v + new S();
        }
        if (v == E.B)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new E[] { E.Z, E.A, E.B }) M0(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M1(x);
    }
}
