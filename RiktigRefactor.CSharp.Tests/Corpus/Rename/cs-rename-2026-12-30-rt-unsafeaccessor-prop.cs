// ATTACK a Q
using System;
using System.Runtime.CompilerServices;
class C { int /*@a*/X { get; set; } = 4; }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_X")] static extern int X(C c); [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<X>k__BackingField")] static extern ref int Y(C c); static void Main() { Console.WriteLine(X(new C()) + Y(new C())); } }
