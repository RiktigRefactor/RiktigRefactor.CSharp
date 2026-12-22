// ATTACK a Hidden
using System.Runtime.CompilerServices;
class C { private int /*@a*/Secret => 42; }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method)] extern static int get_Secret(C c);
  static void Main() { System.Console.WriteLine(get_Secret(new C())); } }
