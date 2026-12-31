// ATTACK a op_True
// ATTACK b op_LogicalNot
using System;
class C { public static bool /*@a*/F(C c) => true; public static bool /*@b*/G(C c) => false; public static implicit operator bool(C c) => false; } class P { static void Main() { if (new C()) Console.WriteLine("t"); else Console.WriteLine("f"); Console.WriteLine(!new C()); } }
