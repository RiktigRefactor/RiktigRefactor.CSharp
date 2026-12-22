// ATTACK a b
// ATTACK b Item2
// ATTACK c first
// ATTACK d left
interface I { (int /*@c*/a, int b) Get(); }
class C : I { public (int a, int b) Get() => (/*@d*/a: 1, b: 2); }
class P { static (int /*@a*/x, int y) F() => (1, 2); static void Main() { var t = F(); (int /*@b*/p, int q) u = (3, 4); System.Console.WriteLine(t.x + t.y + u.p + u.q + new C().Get().a); } }
