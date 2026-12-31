// ATTACK a op_Subtraction
// ATTACK b E2
using System;
class C { } static class /*@b*/E { extension(C) { public static string operator +(C a, C b) => "plus"; } public static string /*@a*/S(C a, C b) => "sub"; }
class P { static void Main() { Console.WriteLine(new C() + new C()); Console.WriteLine(E.op_Addition(new C(), new C())); Console.WriteLine(E.S(new C(), new C())); } }
