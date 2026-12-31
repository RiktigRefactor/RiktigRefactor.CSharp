// ATTACK a M
using System;
interface I { int /*@a*/N => 1; }
class A : I { public virtual int get_M() => 2; }
class P { static void Main() { Console.WriteLine(((I)new A()).N); } }
