// ATTACK a ShouldSerializeB
using System;
public class D { public int B { get; set; } = 2; public bool /*@a*/F() => false; }
class P { static void Main() { Console.WriteLine(System.ComponentModel.TypeDescriptor.GetProperties(typeof(D))[0].ShouldSerializeValue(new D())); } }
