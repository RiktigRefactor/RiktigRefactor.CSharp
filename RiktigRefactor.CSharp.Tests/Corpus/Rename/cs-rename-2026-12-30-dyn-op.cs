// ATTACK a op_Addition
// ATTACK b op_Implicit
using System;
class C { public static C /*@a*/Add(C a, C b) => a; public static int /*@b*/Conv(C a) => 3; }
class P { static void Main() { dynamic d = new C(); try { _ = d + d; Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine(e.GetType()); } try { int i = d; Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
