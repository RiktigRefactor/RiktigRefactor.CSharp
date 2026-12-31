// ATTACK a Q
using System; using System.ComponentModel;
class P { public static string /*@a*/F = "x"; [DefaultValue("F")] public int A { get; set; } static void Main() => Console.WriteLine(((DefaultValueAttribute)typeof(P).GetProperty("A")!.GetCustomAttributes(false)[^1]).Value + F); }
class Q { }
