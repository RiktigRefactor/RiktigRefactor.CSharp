// ATTACK a Chk
using System;
using System.Reflection;
using System.ComponentModel;
[DefaultProperty("Kind")] public class A { public int /*@a*/Kind { get; set; } }
class P { static void Main() { Console.WriteLine(TypeDescriptor.GetDefaultProperty(typeof(A)) != null); } }
