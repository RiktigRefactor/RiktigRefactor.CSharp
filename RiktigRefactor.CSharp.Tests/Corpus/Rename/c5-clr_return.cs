// ATTACK a M
// ATTACK b M2
interface I { object M() => "I.M"; ref int M2(ref int x) { System.Console.WriteLine("I.M2"); return ref x; } }
class D : I { public virtual string /*@a*/N() => "D.N"; public virtual ref readonly int /*@b*/N2(ref int x) { System.Console.WriteLine("D.N2"); return ref x; } }
class P { static void Main() { int v = 0; I i = new D(); System.Console.WriteLine(i.M()); i.M2(ref v); System.Console.WriteLine(new D().N()); new D().N2(ref v); } }
