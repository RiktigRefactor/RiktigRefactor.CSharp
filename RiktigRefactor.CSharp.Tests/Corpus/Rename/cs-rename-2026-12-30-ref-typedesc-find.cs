// ATTACK a T1
using System;
class C { public int /*@a*/Total => 1; } class P { static void Main() { Console.WriteLine(System.ComponentModel.TypeDescriptor.GetProperties(new C()).Find("total", true) != null); } }
