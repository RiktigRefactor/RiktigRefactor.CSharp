// ATTACK a InlineArrayAttribute
// ATTACK b Length
using System;
using System.Runtime.CompilerServices;
[InlineArray(3)] struct A { int /*@b*/e; } namespace System.Runtime.CompilerServices { class /*@a*/Foo(int i) : Attribute { } }
class P { static void Main() { var a = new A(); foreach (var i in a) Console.WriteLine(i); } }
