// ATTACK a M
using System;
using System.Runtime.CompilerServices;
class C { private static int M(int o) => 1; private int /*@a*/N(int o) => 2; }
class P { [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "M")] static extern int X(C? c, int o); static void Main() { try { Console.WriteLine(X(new C(), 1)); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
