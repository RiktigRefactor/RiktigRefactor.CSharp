// ATTACK a Acc
// ATTACK b Mm
using System;
using System.Runtime.CompilerServices;
class C { int /*@b*/M() => 5; }
class P { static void Main() { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "M")] static extern int /*@a*/L(C c); Console.WriteLine(L(new C())); } }
