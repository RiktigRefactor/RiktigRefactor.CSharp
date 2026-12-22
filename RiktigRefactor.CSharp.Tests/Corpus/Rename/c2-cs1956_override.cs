// ATTACK a M
class B<T> { public virtual string M(int x) => "B.int"; public virtual string /*@a*/N(T x) => "B.T"; }
class D : B<int> { public override string M(int x) => "D.int"; }
class P { static void Main() { B<int> b = new D(); System.Console.WriteLine(b.M(1)); System.Console.WriteLine(new B<string>().N("s")); } }
