// ATTACK a _q
using System;
using System.Runtime.CompilerServices;
class C { int /*@a*/_x = 4; }
class P { const string N = "_" + "x"; [UnsafeAccessor(UnsafeAccessorKind.Field, Name = N)] static extern ref int X(C c); static void Main() { Console.WriteLine(X(new C())); } }
