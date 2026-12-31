// ATTACK a Total
using System;
class C { public int /*@a*/Count { get; set; } public int Other; }
class P { static void Main() { dynamic d = "x"; try { var c = new C { Count = d }; } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
