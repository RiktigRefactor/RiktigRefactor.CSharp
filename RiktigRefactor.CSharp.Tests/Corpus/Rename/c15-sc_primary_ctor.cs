// ATTACK a x
// ATTACK b y
// ATTACK c x
// ATTACK d total
class C(int x, int /*@b*/z) { int /*@a*/f = x * 2; int y = 7; public int Get() => f + x + y + z; public int /*@d*/Sum(int total) => total + x; }
class D(int x) : C(x, 1) { int /*@c*/own = 50; public int Get2() => own + Get(); }
class P { static void Main() { System.Console.WriteLine(new C(1, 2).Get() + new D(3).Get2() + new C(1, 1).Sum(5)); } }
