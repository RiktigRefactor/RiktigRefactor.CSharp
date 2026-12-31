// ATTACK a M
using System;
using System.Runtime.CompilerServices;
class C { private int M(object o) => 1; private int /*@a*/N(string o) => 2; }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "M")] static extern int X(C c, object o); static void Main() { Console.WriteLine(X(new C(), "")); } }
