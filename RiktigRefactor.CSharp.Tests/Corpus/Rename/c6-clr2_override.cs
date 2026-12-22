// ATTACK a M
class A { public virtual void M(ref int x) { System.Console.WriteLine("A.M"); } }
class B : A { public virtual void /*@a*/N(out int x) { x = 0; System.Console.WriteLine("B.N"); } }
class C : B { public override void M(ref int x) { System.Console.WriteLine("C.M"); } }
class P { static void Main() { int v = 0; ((A)new C()).M(ref v); ((B)new C()).N(out v); ((A)new B()).M(ref v); } }
