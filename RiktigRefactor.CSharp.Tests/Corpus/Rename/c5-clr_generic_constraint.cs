// ATTACK a M
interface I { string M<T>() where T : class => "I.M"; }
class D : I { public virtual string /*@a*/N<T>() where T : struct => "D.N"; }
class P { static void Main() { System.Console.WriteLine(((I)new D()).M<string>() + new D().N<int>()); } }
