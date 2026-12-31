// ATTACK a _q
// ATTACK b Mm
// ATTACK c Acc
using System;
using System.Runtime.CompilerServices;
class C { int /*@a*/_x = 4; int /*@b*/M() => 5; }
class P { [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_x")] static extern ref int X(C c); [UnsafeAccessor(UnsafeAccessorKind.Method)] static extern int /*@c*/M(C c); static void Main() { Console.WriteLine(X(new C()) + M(new C())); } }
