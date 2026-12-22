// ATTACK a Hidden
// ATTACK b h2
// ATTACK c Other
// ATTACK d Target
using System.Runtime.CompilerServices;
class C { private int /*@a*/Secret() => 42; private int /*@b*/hidden = 7; private int /*@c*/Named() => 1; private int /*@d*/Unused() => 5; }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method)] extern static int Secret(C c);
  [UnsafeAccessor(UnsafeAccessorKind.Field)] extern static ref int hidden(C c);
  [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Na" + "med")] extern static int X(C c);
  [UnsafeAccessor(UnsafeAccessorKind.Method)] extern static int Target(C c);
  static void Main() { System.Console.WriteLine(Secret(new C())); System.Console.WriteLine(hidden(new C())); System.Console.WriteLine(X(new C())); try { Target(new C()); } catch (System.MissingMethodException) { System.Console.WriteLine("MME"); } } }
