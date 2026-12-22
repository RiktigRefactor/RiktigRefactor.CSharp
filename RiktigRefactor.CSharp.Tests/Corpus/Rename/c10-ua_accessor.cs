// ATTACK a Hidden
// ATTACK b Other
using System.Runtime.CompilerServices;
class C { private int /*@a*/Secret => 42; private int /*@b*/Auto { get; set; } = 7; }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Secret")] extern static int A(C c);
  [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<Auto>k__BackingField")] extern static ref int B(C c);
  static void Main() { System.Console.WriteLine(A(new C())); System.Console.WriteLine(B(new C())); } }
