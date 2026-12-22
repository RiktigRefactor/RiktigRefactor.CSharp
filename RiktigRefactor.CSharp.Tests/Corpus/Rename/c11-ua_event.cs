// ATTACK a Changed2
// ATTACK b Go
// ATTACK c J
// ATTACK d y
// ATTACK e Y
using System; using System.Runtime.CompilerServices;
interface /*@c*/I { void /*@b*/Run(); }
class C(int /*@d*/x) : I { private event Action? /*@a*/Changed; void I.Run() => Console.WriteLine("run" + x); public void Fire() => Changed?.Invoke(); public int Get() => x; }
record R(int /*@e*/X);
class P { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "add_Changed")] extern static void Sub(C c, Action a);
  [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "I.Run")] extern static void Run(C c);
  [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "<x>P")] extern static ref int X(C c);
  [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_X")] extern static int RX(R c);
  static void Main() { var c = new C(5); Sub(c, () => Console.WriteLine("changed")); c.Fire(); Run(c); Console.WriteLine(X(c) + c.Get() + RX(new R(1))); } }
