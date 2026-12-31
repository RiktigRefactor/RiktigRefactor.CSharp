// ATTACK a Total
// ATTACK b Two
using System;
class C { public int /*@a*/Count { get; set; } = 3; public event Action? /*@b*/E; public void R() => E?.Invoke(); }
class P { static void Main() { Console.WriteLine(typeof(C).GetMethod("get_Count")?.Invoke(new C(), null)); Console.WriteLine(typeof(C).GetMethod("add_E") != null); } }
