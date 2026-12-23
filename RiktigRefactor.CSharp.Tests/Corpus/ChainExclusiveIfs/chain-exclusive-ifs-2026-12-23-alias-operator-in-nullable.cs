// ATTACK m0 -
// ATTACK m1 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
struct S
{
    public static int operator +(in int a, S b) { Unsafe.AsRef(in a) = 2; return 0; }
    public static int operator +(S b, in int a) { Unsafe.AsRef(in a) = 2; return 0; }
    public static bool operator ==(in int a, S b) { Unsafe.AsRef(in a) = 2; return false; }
    public static bool operator !=(in int a, S b) => false;
    public static implicit operator S(in int a) { Unsafe.AsRef(in a) = 2; return default; }
    public static S operator -(S a) => a;
    public static S operator &(S a, S b) => a;
    public static bool operator true(S a) => false;
    public static bool operator false(S a) => false;
    public override bool Equals(object? o) => false; public override int GetHashCode() => 0;
}
struct T { public static explicit operator T(in int a) { Unsafe.AsRef(in a) = 2; return default; } public static T operator +(T a, T b) => a; }
struct U { public static implicit operator U(in int? a) { Unsafe.AsRef(in a) = 2; return default; } }
class K { public static implicit operator K(in int a) { Unsafe.AsRef(in a) = 2; return new K(); } public void M() { } }
static class X2
{
    extension(int)
    {
        public static int operator *(in int a, K b) { Unsafe.AsRef(in a) = 2; return 0; }
    }
}
class P
{
    static void M0(int? v)
    {
        
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            U u = v;
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(int? v)
    {
        
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            _ = (U)v;
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new int?[] { 0, 1, 2, null }) M0(x);
        foreach (var x in new int?[] { 0, 1, 2, null }) M1(x);
    }
}
