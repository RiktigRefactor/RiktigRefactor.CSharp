// ATTACK a get_M
using System;
interface I { int /*@a*/N() => 1; }
class A : I { public virtual int M => 2; }
class P { static void Main() { Console.WriteLine(((I)new A()).N()); } }
