// ATTACK a M
using System;
interface I { object M() => "I"; }
class A : I { public virtual string /*@a*/N() => "A"; }
class P { static void Main() { Console.WriteLine(((I)new A()).M()); } }
