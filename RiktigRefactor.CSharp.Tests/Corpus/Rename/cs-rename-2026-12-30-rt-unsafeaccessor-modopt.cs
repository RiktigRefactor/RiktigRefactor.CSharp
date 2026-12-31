// ATTACK a M
using System;
using System.Runtime.CompilerServices;
class C { private int M(ref int o) => 1; private int /*@a*/N(in int o) => 2; }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "M")] static extern int X(C c, ref int o); static void Main() { int i = 0; try { Console.WriteLine(X(new C(), ref i)); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
