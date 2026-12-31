// ATTACK a Foo
// ATTACK b BarAttribute
using System;
using System.Reflection;
class /*@a*/OneAttribute : Attribute { } class FooAttribute : Attribute { } class /*@b*/Two : Attribute { } class Bar : Attribute { }
[One, Bar] class P { static void Main() { foreach (var a in typeof(P).GetCustomAttributesData()) Console.WriteLine(a.AttributeType.BaseType!.Name); } }
