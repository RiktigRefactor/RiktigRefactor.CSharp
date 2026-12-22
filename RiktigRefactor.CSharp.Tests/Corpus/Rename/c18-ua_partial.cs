// ATTACK a Peek
// ATTACK b Peek2
using System.Runtime.CompilerServices;
class C { private int Secret() => 42; private int Two() => 2; }
partial class P { private static partial int /*@a*/Secret(C c); [UnsafeAccessor(UnsafeAccessorKind.Method)] private static extern partial int Secret(C c);
  [UnsafeAccessor(UnsafeAccessorKind.Method)] private static partial int Two(C c); private static extern partial int /*@b*/Two(C c);
  static void Main() { System.Console.WriteLine(Secret(new C()) + Two(new C())); } }
