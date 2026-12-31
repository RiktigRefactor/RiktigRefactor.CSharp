// ATTACK a op_Explicit
// ATTACK b op_CheckedAddition
using System;
class C { public static explicit operator int(C c) => 1; public static C operator +(C a, C b) { Console.WriteLine("un"); return a; } public static long /*@a*/F(C c) => 2; public static C /*@b*/G(C a, C b) { Console.WriteLine("ck"); return a; } }
class P { static void Main() { Console.WriteLine((long)new C()); _ = checked(new C() + new C()); } }
