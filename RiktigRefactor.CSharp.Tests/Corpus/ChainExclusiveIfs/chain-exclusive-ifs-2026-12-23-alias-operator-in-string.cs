// ATTACK m0 -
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
    static void M0(string v)
    {
        
        /*@m0*/if (v == "a")
        {
            Console.WriteLine("M0 first");
            S s = v;
        }
        if (v == "b")
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new string[] { "a", "b", "c" }) M0(x);
    }
}
