// ATTACK a op_Addition
using System;
class C { public static string operator +(C a, C b) => "op"; } class D : C { public static string /*@a*/Add(D a, D b) => "add"; }
class P { static void Main() { dynamic d = new D(); Console.WriteLine(d + d); } }
