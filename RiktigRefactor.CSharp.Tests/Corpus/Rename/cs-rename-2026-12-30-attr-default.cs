// ATTACK a Blue
using System;
using System.Reflection;
enum E { /*@a*/Red = 4 } class P { [System.ComponentModel.DefaultValue(typeof(E), "Red")] public E X { get; set; } static void Main() { Console.WriteLine((int)(E)(typeof(P).GetProperty("X")!.GetCustomAttribute<System.ComponentModel.DefaultValueAttribute>()!.Value ?? (E)9)); } }
