// ATTACK a Chk
using System;
using System.Reflection;
using System.ComponentModel;
enum Color { /*@a*/Red = 1, Green } class P { [DefaultValue(typeof(Color), "Red")] public Color X { get; set; } = Color.Red; static void Main() { Console.WriteLine(TypeDescriptor.GetProperties(typeof(P))["X"]!.ShouldSerializeValue(new P())); } }
