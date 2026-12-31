// ATTACK a get_M
using System;
interface I { int M => 1; }
class A : I { public virtual int /*@a*/N() => 2; }
class P { static void Main() { Console.WriteLine(((I)new A()).M); } }
