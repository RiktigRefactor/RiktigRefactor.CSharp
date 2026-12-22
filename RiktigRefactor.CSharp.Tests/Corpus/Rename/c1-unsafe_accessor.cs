// ATTACK a Peek
// ATTACK b Peek2
using System.Runtime.CompilerServices;
class C { private int Secret() => 42; private int hidden = 7; }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method)] extern static int /*@a*/Secret(C c);
  [UnsafeAccessor(UnsafeAccessorKind.Field)] extern static ref int /*@b*/hidden(C c);
  static void Main() { System.Console.WriteLine(Secret(new C())); System.Console.WriteLine(hidden(new C())); } }
