// ATTACK a M
// ATTACK b E
// ATTACK c Q
interface I { (int a, int b) M => (1, 1); event System.Action<object> E { add { System.Console.WriteLine("I.E"); } remove { } } object? Q => "I.Q"; }
class D : I { public (int x, int y) /*@a*/N => (2, 2); public event System.Action<dynamic>? /*@b*/F { add { System.Console.WriteLine("D.F"); } remove { } } public dynamic /*@c*/R => "D.R"; }
class P { static void Main() { I i = new D(); System.Console.WriteLine(i.M); i.E += _ => { }; System.Console.WriteLine(i.Q); var d = new D(); System.Console.WriteLine(d.N); d.F += _ => { }; System.Console.WriteLine(d.R); } }
