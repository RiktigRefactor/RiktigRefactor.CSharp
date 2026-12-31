// ATTACK a Total
// ATTACK b Two
using System;
class C { public int /*@a*/Count { get; set; } = 3; public event Action? /*@b*/E; public void R() => E?.Invoke(); }
class P { static void Main() { var f = typeof(C).GetField("<Count>k__BackingField", (System.Reflection.BindingFlags)52); Console.WriteLine(f?.GetValue(new C())); Console.WriteLine(typeof(C).GetField("E", (System.Reflection.BindingFlags)52) != null); } }
